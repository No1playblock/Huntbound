Shader "Delivery/INT093HeightFogVolume"
{
    Properties { _MainTex ("Source", 2D) = "white" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        CGINCLUDE
        #include "UnityCG.cginc"
        sampler2D _MainTex, _WorldPositionTex, _FloorDistanceTex, _VolumeTex;
        float4 _MainTex_TexelSize;
        float3 _BoundsMin, _BoundsMax, _RayOrigin;
        float3 _Ray00, _Ray10, _Ray01, _Ray11;
        float4 _FogColor, _FogParams, _Flow, _Edge;
        float hash3(float3 p)
        {
            p=frac(p*.1031);
            p+=dot(p,p.yzx+33.33);
            return frac((p.x+p.y)*p.z);
        }
        float noise3(float3 p)
        {
            float3 b=floor(p),f=frac(p); f=f*f*(3-2*f);
            return lerp(lerp(lerp(hash3(b),hash3(b+float3(1,0,0)),f.x),
                             lerp(hash3(b+float3(0,1,0)),hash3(b+float3(1,1,0)),f.x),f.y),
                        lerp(lerp(hash3(b+float3(0,0,1)),hash3(b+float3(1,0,1)),f.x),
                             lerp(hash3(b+float3(0,1,1)),hash3(b+1),f.x),f.y),f.z);
        }
        float2 WorldUv(float2 world)
        { return (world-_BoundsMin.xz)/(_BoundsMax.xz-_BoundsMin.xz); }
        float4 Integrate(v2f_img input):SV_Target
        {
            float2 uv=input.uv;
            float4 surface=tex2D(_WorldPositionTex,uv);
            if(surface.w>1.5) return 0;
            // Immediate depth recording and blits share logical camera viewport UVs.
            float2 rayUv=uv;
            float3 ray=normalize(lerp(lerp(_Ray00,_Ray10,rayUv.x),lerp(_Ray01,_Ray11,rayUv.x),rayUv.y));
            float3 invRay=1/(ray+step(abs(ray),.000001)*.000001);
            float3 a=(_BoundsMin-_RayOrigin)*invRay,b=(_BoundsMax-_RayOrigin)*invRay;
            float3 lo=min(a,b),hi=max(a,b);
            float entry=max(0,max(lo.x,max(lo.y,lo.z)));
            float exit=min(hi.x,min(hi.y,hi.z));
            if(surface.w>.5)exit=min(exit,max(0,dot(surface.xyz-_RayOrigin,ray)));
            if(exit<=entry)return 0;
            int steps=(int)_Edge.z;
            float ds=(exit-entry)/steps,opticalDepth=0;
            [loop] for(int i=0;i<48;i++)
            {
                if(i>=steps)break;
                float3 p=_RayOrigin+ray*(entry+(i+.5)*ds);
                float distance=tex2Dlod(_FloorDistanceTex,float4(WorldUv(p.xz),0,0)).r;
                float outside=smoothstep(_Edge.x,_Edge.x+_Edge.y,distance);
                float h=(p.y-_BoundsMin.y)/(_BoundsMax.y-_BoundsMin.y);
                float vertical=smoothstep(0,.18,h)*(1-smoothstep(.15,1,h));
                vertical*=exp(-max(0,p.y)*_FogParams.y);
                float n=noise3(p*_FogParams.z+float3(_Flow.x*_Flow.z,0,_Flow.y*_Flow.z));
                float varied=lerp(1,smoothstep(.15,.85,n)*1.6,_FogParams.w);
                opticalDepth+=outside*vertical*varied*_FogParams.x*ds;
            }
            float opacity=min(_Flow.w,1-exp(-opticalDepth));
            return float4(_FogColor.rgb,opacity);
        }
        float4 Composite(v2f_img input):SV_Target
        {
            float4 color=tex2D(_MainTex,input.uv);
            float4 surface=tex2D(_WorldPositionTex,input.uv);
            // Full-resolution guards prevent half-resolution fog bleeding across silhouettes/height limits.
            if(surface.w>1.5 || (surface.w>.5 && surface.y>=_BoundsMax.y))return color;
            float4 fog=tex2D(_VolumeTex,input.uv);
            return float4(lerp(color.rgb,fog.rgb,fog.a),color.a);
        }
        ENDCG
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment Integrate
            #pragma target 3.0
            ENDCG
        }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment Composite
            #pragma target 3.0
            ENDCG
        }
    }
}

Shader "Delivery/INT094FloorMixEdge"
{
    Properties
    {
        _MainTex ("Legacy base reference", 2D) = "white" {}
        _Ground0 ("Ground variant 0", 2D) = "white" {}
        _Ground1 ("Ground variant 1", 2D) = "white" {}
        _Ground2 ("Ground variant 2", 2D) = "white" {}
        _Ground3 ("Ground variant 3", 2D) = "white" {}
        _FloorEdgeDistance ("Walkable union boundary", 2D) = "white" {}
        _Tint ("Tint", Color) = (1,1,1,1)
        _VariantSeed ("Fixed room seed", Float) = 0
        _BlendScale ("Mix cells per tile", Float) = 1
        _MixSharpness ("Patch dominance", Range(1,8)) = 1
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off Lighting Off ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct a2v { float4 vertex:POSITION; float2 uv:TEXCOORD0; };
            struct v2f { float4 vertex:SV_POSITION; float2 uv:TEXCOORD0; float2 ground:TEXCOORD1; };
            // Four samples, no texture array, dynamic sampler indexing, time or rotated UVs.
            sampler2D _Ground0, _Ground1, _Ground2, _Ground3;
            sampler2D _FloorEdgeDistance;
            float4 _FloorEdgeUv;
            fixed4 _Tint;
            float _VariantSeed, _BlendScale, _MixSharpness;
            float4 _FadeAxis, _FadeRange;
            v2f vert(a2v v)
            {
                v2f o; o.vertex=UnityObjectToClipPos(v.vertex); o.uv=v.uv;
                o.ground=mul(unity_ObjectToWorld,v.vertex).xz; return o;
            }
            float cellHash(float2 p)
            {
                float2 q=frac(p*float2(.1031,.1030));
                q+=dot(q,q.yx+33.33);
                return frac((q.x+q.y)*q.x);
            }
            float valueNoise(float2 p)
            {
                float2 cell=floor(p), f=frac(p); f=f*f*(3-2*f);
                return lerp(lerp(cellHash(cell),cellHash(cell+float2(1,0)),f.x),
                    lerp(cellHash(cell+float2(0,1)),cellHash(cell+1),f.x),f.y);
            }
            float4 cellChoice(float2 cell)
            {
                float index=floor(cellHash(cell)*4);
                return 1-step(.5,abs(float4(0,1,2,3)-index));
            }
            fixed4 frag(v2f i):SV_Target
            {
                float2 seed=float2(_VariantSeed*.0137,_VariantSeed*.0193);
                float2 mixPoint=i.uv*_BlendScale+seed;
                // Continuous low-frequency warping removes straight grid boundaries.
                mixPoint+=(float2(valueNoise(mixPoint*.73+17.1),valueNoise(mixPoint*.73+53.7))-.5)*.8;
                float2 cell=floor(mixPoint), f=frac(mixPoint);
                f=smoothstep(.15,.85,f);
                float4 weights=lerp(lerp(cellChoice(cell),cellChoice(cell+float2(1,0)),f.x),
                    lerp(cellChoice(cell+float2(0,1)),cellChoice(cell+1),f.x),f.y);
                weights = pow(weights, _MixSharpness);
                weights /= max(dot(weights, float4(1,1,1,1)), .00001);
                // All variants use the same continuous UV so brick courses never rotate or jump.
                fixed4 c=(tex2D(_Ground0,i.uv)*weights.x+tex2D(_Ground1,i.uv)*weights.y+
                    tex2D(_Ground2,i.uv)*weights.z+tex2D(_Ground3,i.uv)*weights.w)*_Tint;
                float distanceToEdge = tex2D(_FloorEdgeDistance, i.ground * _FloorEdgeUv.xy + _FloorEdgeUv.zw).r * .6;
                float2 grainPoint = i.ground + float2(3.1, 2.7);
                float roughness = valueNoise(grainPoint * 12);
                float stones = valueNoise(grainPoint * 31);
                float chips = valueNoise(grainPoint * 8);
                // Measure inward only. This adds no decorative floor outside the playable mesh.
                float nick = lerp(.012, .062, roughness * chips + .25 * stones);
                c.a *= smoothstep(nick - .012, nick + .012, distanceToEdge);
                float shoulder = 1 - smoothstep(.105 + .065 * chips, .23 + .12 * roughness, distanceToEdge);
                float3 grit = lerp(float3(.137, .12, .116), float3(.33, .279, .218), saturate(.5 * stones + .75 * roughness));
                grit = lerp(grit, c.rgb, .15);
                c.rgb = lerp(c.rgb, grit, shoulder * .84);
                if(_FadeRange.z>.5)c.a*=1-smoothstep(_FadeRange.x,_FadeRange.y,dot(i.ground,_FadeAxis.xy));
                return c;
            }
            ENDCG
        }
    }
}

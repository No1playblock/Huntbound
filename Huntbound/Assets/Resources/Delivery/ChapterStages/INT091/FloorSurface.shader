Shader "Delivery/INT091FloorSurface"
{
    Properties { _MainTex ("Ground tile", 2D) = "white" {} _Tint ("Tint", Color) = (1,1,1,1) }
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
            sampler2D _MainTex; fixed4 _Tint; float4 _FadeAxis, _FadeRange;
            v2f vert(a2v v) { v2f o; o.vertex=UnityObjectToClipPos(v.vertex); o.uv=v.uv; o.ground=mul(unity_ObjectToWorld,v.vertex).xz; return o; }
            fixed4 frag(v2f i):SV_Target { fixed4 c=tex2D(_MainTex,i.uv)*_Tint; if(_FadeRange.z>.5)c.a*=1-smoothstep(_FadeRange.x,_FadeRange.y,dot(i.ground,_FadeAxis.xy));return c; }
            ENDCG
        }
    }
}

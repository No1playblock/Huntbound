Shader "Delivery/RoomOne090PassageFade"
{
    Properties
    {
        [PerRendererData] _MainTex ("Existing paving", 2D) = "white" {}
        _Tint ("Paving tint", Color) = (1,1,1,1)
        _FadeWorldX ("Fade start and end world X", Vector) = (7,8.8,0,0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="False" }
        Cull Off Lighting Off ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 vertex : SV_POSITION; float2 uv : TEXCOORD0; float worldX : TEXCOORD1; };
            sampler2D _MainTex; fixed4 _Tint; float4 _FadeWorldX;
            v2f vert(appdata v) { v2f o; o.vertex=UnityObjectToClipPos(v.vertex); o.uv=v.uv; o.worldX=mul(unity_ObjectToWorld,v.vertex).x; return o; }
            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 c=tex2D(_MainTex,i.uv)*_Tint;
                c.a*=1-smoothstep(_FadeWorldX.x,_FadeWorldX.y,i.worldX);
                return c;
            }
            ENDCG
        }
    }
}

Shader "Delivery/INT092OuterRootFade"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        _Tint ("Placement tint", Color) = (1,1,1,1)
        _RootFadeRange ("Root UV fade range", Vector) = (0,.2,0,0)
        [HideInInspector] _RendererColor ("RendererColor", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
        [PerRendererData] _AlphaTex ("External Alpha", 2D) = "white" {}
        [PerRendererData] _EnableExternalAlpha ("External Alpha enable", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="False" }
        Cull Off Lighting Off ZWrite Off
        Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex SpriteVert
            #pragma fragment RootFrag
            #pragma multi_compile _ ETC1_EXTERNAL_ALPHA
            #include "UnitySprites.cginc"
            fixed4 _Tint;
            float4 _RootFadeRange;
            fixed4 RootFrag(v2f input) : SV_Target
            {
                // Tight full-rect outer assets only. Independent opt-in root UV range.
                fixed4 color = SampleSpriteTexture(input.texcoord) * _Tint;
                color.a *= smoothstep(_RootFadeRange.x, _RootFadeRange.y, input.texcoord.y);
                color.rgb *= color.a;
                return color;
            }
            ENDCG
        }
    }
}

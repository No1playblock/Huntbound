Shader "Delivery/MailEchoNeon"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _NeonColor ("Neon", Color) = (0.12,1,0.8,1)
        _NeonMix ("Remap", Range(0,1)) = 0.9
        _Minimum ("Dark pixel brightness", Range(0,1)) = 0.65
        _Rim ("Inner edge brightness", Range(0,1)) = 0.35
        [HideInInspector] _RendererColor ("RendererColor", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
        [PerRendererData] _AlphaTex ("External Alpha", 2D) = "white" {}
        [PerRendererData] _EnableExternalAlpha ("Enable External Alpha", Float) = 0
        [PerRendererData] _SpriteUVRect ("Sprite UV limits", Vector) = (0,0,1,1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
        Cull Off Lighting Off ZWrite Off
        Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex SpriteVert
            #pragma fragment NeonFrag
            #pragma target 2.0
            #pragma multi_compile_instancing
            #pragma multi_compile_local _ PIXELSNAP_ON
            #pragma multi_compile _ ETC1_EXTERNAL_ALPHA
            #include "UnitySprites.cginc"
            float4 _MainTex_TexelSize, _SpriteUVRect;
            fixed4 _NeonColor;
            float _NeonMix, _Minimum, _Rim;
            fixed AlphaAt(float2 uv)
            {
                float2 halfTexel = _MainTex_TexelSize.xy * .5;
                return SampleSpriteTexture(clamp(uv, _SpriteUVRect.xy + halfTexel, _SpriteUVRect.zw - halfTexel)).a;
            }
            fixed4 NeonFrag(v2f input) : SV_Target
            {
                fixed4 source = SampleSpriteTexture(input.texcoord);
                float luminance = dot(source.rgb, float3(.2126,.7152,.0722));
                float core = lerp(_Minimum, 1, luminance);
                float2 step = _MainTex_TexelSize.xy;
                float neighbour = min(min(AlphaAt(input.texcoord + float2(step.x,0)), AlphaAt(input.texcoord - float2(step.x,0))),
                                      min(AlphaAt(input.texcoord + float2(0,step.y)), AlphaAt(input.texcoord - float2(0,step.y))));
                // Remap dark source pixels rather than multiplying them darker. No camera bloom required.
                fixed3 color = lerp(source.rgb, _NeonColor.rgb * core, _NeonMix);
                color = lerp(color, saturate(_NeonColor.rgb * 1.3), saturate(source.a - neighbour) * _Rim);
                fixed alpha = source.a * input.color.a;
                return fixed4(color * input.color.rgb * alpha, alpha);
            }
            ENDCG
        }
    }
}

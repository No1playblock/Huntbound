Shader "Delivery/INT093HeightFogDepth"
{
    SubShader
    {
        Tags { "RenderType"="Transparent" }
        Cull Off ZWrite Off ZTest Always Blend Off
        CGINCLUDE
        #include "UnityCG.cginc"
        sampler2D _DepthMainTex;
        float4 _DepthTint, _DepthFlip;
        float _SurfaceKind, _AlphaClip;
        float4 _DepthFadeAxis, _DepthFadeRange;
        struct inputData { float4 vertex:POSITION; float2 uv:TEXCOORD0; };
        struct depthData { float4 vertex:SV_POSITION; float2 uv:TEXCOORD0; float3 world:TEXCOORD1; };
        depthData SpriteDepth(inputData input)
        {
            depthData output;
            input.vertex.xy *= _DepthFlip.xy;
            output.vertex = UnityObjectToClipPos(input.vertex);
            output.world = mul(unity_ObjectToWorld,input.vertex).xyz;
            output.uv = input.uv;
            return output;
        }
        depthData MeshDepth(inputData input)
        {
            depthData output;
            output.vertex = UnityObjectToClipPos(input.vertex);
            output.world = mul(unity_ObjectToWorld,input.vertex).xyz;
            output.uv = input.uv;
            return output;
        }
        float4 SpritePosition(depthData input):SV_Target
        {
            clip(tex2D(_DepthMainTex,input.uv).a * _DepthTint.a - _AlphaClip);
            return float4(input.world,_SurfaceKind);
        }
        float4 MeshPosition(depthData input):SV_Target
        {
            if(_DepthFadeRange.z>.5)
                clip(1-smoothstep(_DepthFadeRange.x,_DepthFadeRange.y,dot(input.world.xz,_DepthFadeAxis.xy))-_AlphaClip);
            return float4(input.world,2);
        }
        ENDCG
        Pass
        {
            CGPROGRAM
            #pragma vertex SpriteDepth
            #pragma fragment SpritePosition
            #pragma target 3.0
            ENDCG
        }
        Pass
        {
            CGPROGRAM
            #pragma vertex MeshDepth
            #pragma fragment MeshPosition
            #pragma target 3.0
            ENDCG
        }
    }
}

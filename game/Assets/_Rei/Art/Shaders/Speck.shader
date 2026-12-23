// Small round things in the air: specks, sparks, puffs of dust and smoke. Flat like cut paper, with a soft edge.
// They fade right in front of the camera and far away, so no single one ever covers the picture.
Shader "Rei/Speck"
{
    Properties
    {
        [MainColor] _BaseColor("Color", Color) = (1, 1, 1, 1)
        _Edge("How soft the edge is", Range(0.02, 1)) = 0.3
        _Lumpy("How crooked the outline is", Range(0, 0.4)) = 0
        _Near("Metres in front of the camera where it is gone", Float) = 1.5
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float _Edge, _Lumpy, _Near;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; half4 color : COLOR; float2 at : TEXCOORD0; };

            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 world = TransformObjectToWorld(input.positionOS.xyz);
                float far = distance(world, _WorldSpaceCameraPos);
                output.positionCS = TransformWorldToHClip(world);
                output.color = input.color * _BaseColor;
                output.color.a *= saturate((far - _Near) / max(_Near, 0.01)) * exp(-far * 0.009);
                output.at = input.uv * 2.0 - 1.0;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float around = atan2(input.at.y, input.at.x);
                float size = 1.0 - _Lumpy * (0.5 + 0.3 * sin(around * 3.0 + 1.3) + 0.2 * sin(around * 5.0));
                half inside = 1.0 - smoothstep(size * (1.0 - _Edge), size, length(input.at));
                return half4(input.color.rgb, input.color.a * inside);
            }
            ENDHLSL
        }
    }
}

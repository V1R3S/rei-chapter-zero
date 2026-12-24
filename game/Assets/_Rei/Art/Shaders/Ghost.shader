// The hero behind a wall, a roof or a door: a soft pale outline of it, drawn over whatever covers it.
// So nothing has to be cut open or dissolved, and you still always know where you are.
// It is the last material of the rabbit. It only draws where the rabbit is hidden (depth test Greater) and where the rabbit
// itself was not drawn (Paint_Toy stamps bit 4 where you see it), and every pixel only once.
Shader "Rei/Ghost"
{
    Properties
    {
        _Tint("Color, alpha: how strong", Color) = (0.72, 0.93, 0.96, 0.34)
        _Rim("How much brighter its edge is", Range(0, 2)) = 0.9
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent+2" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZTest Greater
        ZWrite Off
        Stencil { Ref 4 ReadMask 4 WriteMask 4 Comp NotEqual Pass Replace }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                float _Rim;
            CBUFFER_END

            struct Varyings { float4 positionCS : SV_POSITION; half edge : TEXCOORD0; };

            Varyings vert(float4 positionOS : POSITION, float3 normalOS : NORMAL)
            {
                Varyings output;
                float3 positionWS = TransformObjectToWorld(positionOS.xyz);
                output.positionCS = TransformWorldToHClip(positionWS);
                half facing = saturate(dot(TransformObjectToWorldNormal(normalOS), normalize(_WorldSpaceCameraPos - positionWS)));
                output.edge = 1.0 - facing;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half edge = input.edge * input.edge;
                return half4(_Tint.rgb * (1.0 + edge * _Rim), saturate(_Tint.a * (0.7 + edge * _Rim)));
            }
            ENDHLSL
        }
    }
}

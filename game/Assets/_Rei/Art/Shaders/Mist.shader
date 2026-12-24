// The mist in the deep: wide sheets that slowly rise and sink. Below lies a thick one, above it thin ones that move another way,
// so a rock goes softly into it and you cannot see how deep it is.
Shader "Rei/Mist"
{
    Properties
    {
        [MainColor] _BaseColor("Crest", Color) = (0.45, 0.46, 0.82, 1)
        _Low("Hollow", Color) = (0.2, 0.16, 0.45, 1)
        _Cover("How much of it is there: 1 is a thick sheet", Range(0, 1)) = 1
        _Size("Metres from crest to crest", Float) = 22
        _High("Metres it rises", Float) = 2.5
        _Way("Metres per second, x and z", Vector) = (0.6, 0.2, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent-20" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Name "Mist"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Haze.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor, _Low;
                float _Cover, _Size, _High;
                float4 _Way;
            CBUFFER_END

            float4 _ReiLampPos, _ReiLampDir, _ReiLampColor;

            float Hash(float2 p) { p = frac(p * float2(123.34, 345.45)); p += dot(p, p + 34.345); return frac(p.x * p.y); }
            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * f * (f * (f * 6.0 - 15.0) + 10.0);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1.0), f.x), f.y);
            }
            // Round backs and narrow hollows, like wool.
            float Wool(float2 at)
            {
                float2 p = (at + _Way.xy * _Time.y) / _Size;
                float big = 1.0 - abs(2.0 * Noise(p) - 1.0), small = 1.0 - abs(2.0 * Noise(p * 2.3 + 5.2 + _Time.y * 0.03) - 1.0);
                return saturate(big * 0.68 + small * 0.32);
            }

            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; float2 uv : TEXCOORD1; };

            Varyings vert(float4 positionOS : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(positionOS.xyz);
                output.positionWS.y += (Wool(output.positionWS.xz) - 0.5) * _High;
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.uv = uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float wool = Wool(input.positionWS.xz);
                half3 color = lerp(_Low.rgb, _BaseColor.rgb, smoothstep(0.25, 0.95, wool));
                float alpha = lerp(smoothstep(0.35, 0.85, wool) * _Cover, 1.0, step(0.999, _Cover));
                float2 rim = abs(input.uv - 0.5) * 2.0;
                alpha *= smoothstep(1.0, 0.8, max(rim.x, rim.y)); // never a straight end
                if (_ReiLampPos.w > 0.0)
                {
                    float3 toLamp = normalize(_ReiLampPos.xyz - input.positionWS);
                    float inside = smoothstep(_ReiLampDir.w, _ReiLampColor.w, dot(-toLamp, _ReiLampDir.xyz));
                    color = lerp(color, _ReiLampColor.rgb * (0.2 + 0.4 * wool), inside * 0.7);
                }
                float far = max(distance(_WorldSpaceCameraPos, input.positionWS) - 8.0, 0.0);
                color = lerp(color, unity_FogColor.rgb, (1.0 - exp(-far * unity_FogParams.y * 0.6931)) * 0.86);
                color += Haze(_WorldSpaceCameraPos, input.positionWS);
                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
}

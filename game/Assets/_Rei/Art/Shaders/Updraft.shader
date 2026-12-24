// The storm that lifts you in the gorge: a column of mist and rain that is pulled upwards and turns, wide at the top like a funnel.
// It is drawn on the cone of Rules.cs (BeamMesh). uv.x runs once around it, uv.y from its foot to its top.
// Most of it has the color of the wet night. Deep inside runs a thread of gold, because gold means the way: this storm helps you.
Shader "Rei/Updraft"
{
    Properties
    {
        _BaseColor("Color of the dark veils in it", Color) = (0.06, 0.15, 0.19, 1)
        _Pale("Color of the rain that is pulled up", Color) = (0.62, 0.80, 0.84, 1)
        _Gold("Color of the thread inside: gold means the way", Color) = (1, 0.76, 0.29, 1)
        _Strength("How much it hides", Range(0, 1)) = 0.9
        _Rise("How fast it climbs", Float) = 0.55
        _Turn("How fast it turns", Float) = 0.22
        _Twist("How often the bands wind around it on the way up", Float) = 2.4
        _Sway("Metres its top sways", Float) = 0.7
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Name "Updraft"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Haze.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor, _Pale, _Gold;
                float _Strength, _Rise, _Turn, _Twist, _Sway;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 normalWS : TEXCOORD0; float3 positionWS : TEXCOORD1; float2 uv : TEXCOORD2; };

            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 at = TransformObjectToWorld(input.positionOS.xyz);
                // It never stands still: the higher, the more it is pushed around.
                float high = input.uv.y;
                at.xz += float2(sin(_Time.y * 0.7 + high * 4.0 + at.z * 0.05), cos(_Time.y * 0.53 + high * 3.1 + at.x * 0.05)) * (_Sway * high * high);
                output.positionWS = at;
                output.positionCS = TransformWorldToHClip(at);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = input.uv;
                return output;
            }

            half Cloudy(float2 at) { return SAMPLE_TEXTURE2D(_ReiNoise, sampler_ReiNoise, at).r; }

            half4 frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                float time = _Time.y, around = uv.x + input.positionWS.x * 0.013; // every column begins somewhere else
                // Bands of pale mist wind around a dark middle and climb. Pale beside dark is seen in front of every background,
                // near and far: a column that was only pale, or only dark, vanished in the mist of the gorge.
                float2 climb = float2(uv.y * _Twist - time * _Turn, -time * _Rise);
                half big = Cloudy(float2(uv.x * 2.0 + climb.x, uv.y * 0.30 + climb.y * 0.5) + around);
                half fine = Cloudy(float2(uv.x * 5.0 + climb.x * 1.6, uv.y * 0.6 + climb.y * 1.3) + 0.37);
                half spiral = 0.5 + 0.5 * sin((uv.x * 2.0 + climb.x + around) * 6.2832);
                half band = smoothstep(0.38, 0.66, spiral * 0.5 + big * 0.32 + fine * 0.18);
                // Rain that falls upwards: thin pale lines inside the bands, faster than they are.
                half lines = smoothstep(0.72, 0.95, Cloudy(float2(uv.x * 13.0 + climb.x * 2.6, uv.y * 0.22 + climb.y * 2.4) + 0.71));
                half facing = abs(dot(normalize(input.normalWS), normalize(_WorldSpaceCameraPos - input.positionWS)));
                half body = pow(facing, 1.2); // soft at the outline: a column of air, not a tube
                half ends = smoothstep(0.0, 0.10, uv.y) * smoothstep(1.0, 0.80, uv.y);
                half hides = saturate((0.50 + 0.40 * band + 0.25 * lines) * (0.30 + 0.70 * body) * ends * _Strength);
                half3 color = lerp(_BaseColor.rgb * (0.7 + 0.6 * fine), _Pale.rgb * (0.72 + 0.28 * fine), saturate(band * 0.85 + lines * 0.5));
                // The thread of gold deep inside. You see it best where you look through the middle.
                half thread = smoothstep(0.80, 0.97, Cloudy(float2(uv.x * 3.0 - climb.x * 2.2, uv.y * 0.9 + climb.y * 1.8) + 0.13)) * pow(facing, 2.5) * ends;
                color = lerp(color, _Gold.rgb, saturate(thread * 1.6));
                hides = saturate(hides + thread * 0.55);
                // It stands in the same mist as everything else, but it never drowns in it: you have to find it from far away.
                half4 mist = Mist(_WorldSpaceCameraPos, input.positionWS);
                color = lerp(color, mist.rgb, mist.a * 0.3);
                return half4(color, hides * (1.0 - mist.a * 0.2));
            }
            ENDHLSL
        }
    }
}

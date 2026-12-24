// The hero behind grass or below an edge. Three materials draw it in three steps, only where something stands in front of it:
// 1 marks these pixels, 2 empties their depth (then Paint_Toy draws the hero as always), 3 lays a little of the grass over it.
// So you always know where you are, and you still see that you are hidden. The numbers of each step are set in Actors.cs.
Shader "Rei/Through"
{
    Properties
    {
        _Tint("What lies over the hero", Color) = (0.26, 0.43, 0.61, 0.4)
        [Enum(UnityEngine.Rendering.CompareFunction)] _Depth("Depth test", Float) = 5
        [Enum(Off, 0, On, 1)] _Write("Writes depth", Float) = 0
        _Channels("Channels it writes", Float) = 0
        [Enum(UnityEngine.Rendering.CompareFunction)] _Mark("Test of the mark", Float) = 8
        [Enum(UnityEngine.Rendering.StencilOp)] _Then("What happens to the mark", Float) = 2
        _Far("Pushed to the end of the world", Range(0, 1)) = 0
    }
    SubShader
    {
        // After the world. Paint_Toy, the hero itself, comes at Geometry+20.
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry+10" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZTest [_Depth]
        ZWrite [_Write]
        ColorMask [_Channels]
        Offset -1, -1
        Stencil { Ref 8 ReadMask 8 WriteMask 8 Comp [_Mark] Pass [_Then] }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                float _Depth, _Write, _Channels, _Mark, _Then, _Far;
            CBUFFER_END
            float _ReiInGrass; // 0 to 1, from HeroLook
            float4 _ReiHero;
            #include "SeeThrough.hlsl"

            float4 vert(float4 positionOS : POSITION) : SV_POSITION
            {
                float4 positionCS = TransformObjectToHClip(positionOS.xyz);
                #if UNITY_REVERSED_Z
                    if (_Far > 0.5) positionCS.z = 0.0;
                #else
                    if (_Far > 0.5) positionCS.z = positionCS.w * 0.99999;
                #endif
                return positionCS;
            }

            half4 frag(float4 positionCS : SV_POSITION) : SV_Target
            {
                clip(_ReiInGrass - 0.01);
                if (_Mark > 7.5 && _ReiInGrass < 0.5) discard; // no dots: it is there or it is not
                return _Tint;
            }
            ENDHLSL
        }
    }
}

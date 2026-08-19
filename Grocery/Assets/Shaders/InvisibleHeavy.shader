// Assets/Shaders/InvisibleHeavy.shader
Shader "Unlit/InvisibleHeavy"
{
    Properties {
        _WorkIters ("Work Iters", Float) = 256
        _StereoMask("Stereo Mask (0=L,1=R,2=Both)", Int) = 2
        _DebugVisible ("DEBUG: Visible (0/1)", Float) = 0
        _DebugAlpha  ("DEBUG: Alpha (0..1)", Range(0,1)) = 0.2
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalRenderPipeline" "Queue"="Geometry" }

        Pass
        {
            Name "InvisibleHeavy"
            Cull Back
            ZWrite Off
            ZTest LEqual
            Blend Off
            // ColorMask is controlled in code below to support debug-visibility

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes { float4 positionOS: POSITION; float2 uv : TEXCOORD0; };
            struct Varyings  { float4 positionHCS: SV_POSITION; float2 uv : TEXCOORD0; };

            CBUFFER_START(UnityPerMaterial)
            float _WorkIters;
            int   _StereoMask;   // 0=Left, 1=Right, 2=Both
            float _DebugVisible; // 0 or 1
            float _DebugAlpha;   // 0..1
            CBUFFER_END

            Varyings vert(Attributes v){
                Varyings o;
                o.positionHCS = TransformObjectToHClip(v.positionOS.xyz);
                o.uv = v.uv;
                return o;
            }

            float4 frag(Varyings i) : SV_Target
            {
                // Monocular gating for single-pass stereo
                #if defined(UNITY_SINGLE_PASS_STEREO)
                if (_StereoMask != 2 && unity_StereoEyeIndex != _StereoMask) {
                    return 0;
                }
                #endif

                // Heavy ALU loop -> fragment-bound work
                float2 p = i.uv * 2.0 - 1.0;
                float acc = 0.0;
                [loop]
                for (int k = 0; k < (int)_WorkIters; ++k) {
                    float t = dot(p,p) + (k * 0.0001618);
                    acc = mad(rsqrt(abs(t) + 1e-5), 1.0001, acc);
                    p = frac(p * 1.127 + 0.013);
                }

                // Debug tint (faint orange) vs. invisible
                if (_DebugVisible >= 0.5) {
                    return float4(1.0, 0.6, 0.1, _DebugAlpha); // faint orange
                } else {
                    // Invisible: write nothing (ColorMask 0 effect)
                    return 0;
                }
            }
            ENDHLSL
        }
    }
    CustomEditor "UnityEditor.ShaderGraph.DefaultShaderGUI"
}

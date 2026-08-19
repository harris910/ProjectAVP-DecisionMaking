Shader "Custom/ExpensiveHCOShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        _Iterations ("Loop Iterations", Range(1, 500)) = 100
        _TextureSamples ("Texture Samples", Range(1, 50)) = 20
        _MathComplexity ("Math Complexity", Range(1, 100)) = 50
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float3 worldPos : TEXCOORD1;
                float3 normal : TEXCOORD2;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _Color;
            int _Iterations;
            int _TextureSamples;
            int _MathComplexity;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.normal = UnityObjectToWorldNormal(v.normal);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float4 result = float4(0, 0, 0, 1);
                
                // EXPENSIVE: Multiple texture samples
                for(int t = 0; t < _TextureSamples; t++)
                {
                    float2 offset = float2(sin(_Time.y + t), cos(_Time.y + t)) * 0.01;
                    result += tex2D(_MainTex, i.uv + offset);
                }
                result /= _TextureSamples;
                
                // EXPENSIVE: Nested loops with trigonometry
                float mathResult = 0;
                for(int i = 0; i < _Iterations; i++)
                {
                    float angle = (float)i / _Iterations * 6.28318;
                    
                    for(int j = 0; j < _MathComplexity; j++)
                    {
                        mathResult += sin(angle * j + _Time.y) * cos(angle + j);
                        mathResult += tan(angle * 0.1) * 0.01;
                    }
                }
                mathResult /= (_Iterations * _MathComplexity);
                
                // Combine results
                result.rgb *= _Color.rgb;
                result.rgb += mathResult * 0.1;
                
                return result;
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}
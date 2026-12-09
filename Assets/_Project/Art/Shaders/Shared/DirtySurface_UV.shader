Shader "Custom/DirtySurface_UV"
{
    Properties
    {
        [MainTexture] _MainTex ("Clean Texture", 2D) = "white" {}
        _DirtTex ("Dirt Texture", 2D) = "gray" {}
        [NoScaleOffset] _Mask ("Dust Mask (R)", 2D) = "white" {}
        _MaskStrength ("Mask Strength", Range(0,1)) = 1.0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float3 normalOS : NORMAL;
            };

            struct Varyings {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 positionWS : TEXCOORD2;
            };

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_DirtTex); SAMPLER(sampler_DirtTex);
            TEXTURE2D(_Mask);    SAMPLER(sampler_Mask);
            float _MaskStrength;

            Varyings vert(Attributes IN) {
                Varyings OUT;
                VertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionCS = pos.positionCS;
                OUT.positionWS = pos.positionWS;
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target {
                // Читаем маску (0 = грязно, 1 = чисто)
                float mask = SAMPLE_TEXTURE2D(_Mask, sampler_Mask, IN.uv).r * _MaskStrength;
                
                // Читаем текстуры
                float4 cleanCol = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);
                float4 dirtCol  = SAMPLE_TEXTURE2D(_DirtTex, sampler_DirtTex, IN.uv);
                
                // Смешиваем: где маска 0 - грязь, где 1 - чистота
                float3 albedo = lerp(dirtCol.rgb, cleanCol.rgb, mask);

                // Простое освещение, чтобы пол не был черным
                Light mainLight = GetMainLight();
                float NdotL = saturate(dot(normalize(IN.normalWS), mainLight.direction));
                float3 lighting = mainLight.color * NdotL + 0.2; // +0.2 это фейковый ambient свет

                return half4(albedo * lighting, 1.0);
            }
            ENDHLSL
        }
    }
}
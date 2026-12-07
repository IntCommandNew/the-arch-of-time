// The "Then" plate of the Then & Now photo, first pass: draws the academy (a hidden copy of its meshes) as data
// for EngraveFilter, not as colours: R = tone (the surface's lightness under a fixed light, 1 = paper white),
// G = distance from the camera (0 near .. 1 far), B and A = the surface's direction in view space (x, y).
// Unlit: the real light of the AR scene plays no part. Only rendered by ThenPlate's own camera.
Shader "TheArchOfTime/EngraveSource"
{
    Properties
    {
        _BaseMap ("Base map", 2D) = "white" {}
        _BaseColor ("Base colour", Color) = (1, 1, 1, 1)
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "EngraveSource"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite On
            ZTest LEqual
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
            CBUFFER_END

            // Set by ThenPlate for each plate (globals: the same for every copied material).
            float3 _EngraveLightDir;  // towards the light, world space
            float _EngraveAmbient;    // tone of a surface facing away from the light
            float _EngraveWhite;      // a surface colour this light or lighter counts as white paper
            float _EngraveNear;       // camera distance mapped to G = 0
            float _EngraveFar;        // camera distance mapped to G = 1

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float viewDepth : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(positionWS);
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.viewDepth = -TransformWorldToView(positionWS).z;
                return output;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float3 normalWS = normalize(input.normalWS);
                half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).rgb * _BaseColor.rgb;
                // Lightness as the eye sees it (sRGB-ish), so dark paint reads dark.
                float lightness = sqrt(saturate(dot(albedo, half3(0.2126, 0.7152, 0.0722))));
                lightness = saturate(lightness / max(0.01, _EngraveWhite)); // pale walls white, glass stays dark
                float lit = saturate(dot(normalWS, normalize(_EngraveLightDir)));
                float tone = lightness * lerp(_EngraveAmbient, 1.0, lit);

                float depth = saturate((input.viewDepth - _EngraveNear) / max(0.0001, _EngraveFar - _EngraveNear));
                float3 normalVS = TransformWorldToViewDir(normalWS, true);
                return float4(tone, depth, normalVS.x * 0.5 + 0.5, normalVS.y * 0.5 + 0.5);
            }
            ENDHLSL
        }
    }
}

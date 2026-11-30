// The In Iasi backdrop (Backdrop.cs): a box around the academy, a pavement floor and four sky walls, that hides
// the real street and buildings behind it. Only what lies near the user is clear (user, 29 Nov 2026, after two
// phone tests): clear within 3 m of the camera (horizontal), solid from 5 m (_NearRadius, _NearFade), so the
// user stands on the real street and sees the box everywhere else.
// Seen from outside (user, 29 Nov 2026, 3rd phone test: no fade on the box's edges from outside): on each side of
// the box the user stands outside of, the box fades out towards that side's edge (_EdgeFade metres), so the
// floor's edge and the side walls' ends blend into the real world, and the wall on that side (on the edge
// itself) is clear and never hides the academy. Gated over the first 2 m outside, so nothing pops when the user
// walks out. Inside the box nothing changes: where the floor and the walls meet stays solid.
// The walls also fade out towards their top, into the real sky.
// Drawn before the contact shadow and the shadow catcher (Transparent-11, -10), so their shadows fall on it.
Shader "TheArchOfTime/Backdrop"
{
    Properties
    {
        _Sky ("Sky wall (1) or pavement (0)", Float) = 0
        _BaseMap ("Pavement texture", 2D) = "white" {}
        _BaseColor ("Pavement tint", Color) = (1, 1, 1, 1)
        _TileMetres ("Pavement: metres per texture tile", Float) = 4
        _HorizonColor ("Sky at the horizon", Color) = (0.74, 0.84, 0.94, 1)
        _ZenithColor ("Sky at the top of the wall", Color) = (0.42, 0.62, 0.88, 1)
        _TopFade ("Walls: share of the height that fades out at the top", Range(0.01, 1)) = 0.25
        _NearRadius ("Metres from the user where the box is solid", Float) = 5
        _NearFade ("Metres before that where it starts to show", Float) = 2
        _EdgeFade ("Seen from outside: metres from the box's edge to solid", Float) = 8
        // Set per renderer by Backdrop.cs (a property block).
        [HideInInspector] _Box ("Box min x, min z, max x, max z (object units)", Vector) = (0, 0, 0, 0)
        [HideInInspector] _MetresPerUnit ("Metres per object unit", Float) = 1
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent-20"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            Name "Backdrop"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half4 _HorizonColor;
                half4 _ZenithColor;
                float _Sky;
                float _TileMetres;
                half _TopFade;
                float _NearRadius;
                float _NearFade;
                float _EdgeFade;
                float4 _Box;
                float _MetresPerUnit;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float2 tileUV : TEXCOORD1;
                float height : TEXCOORD2;
                half3 normalWS : TEXCOORD3;
                float2 positionXZ : TEXCOORD4; // object units
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                // The pavement is laid along the academy's walls, in metres whatever the box's scale.
                output.tileUV = input.positionOS.xz * (_MetresPerUnit / max(_TileMetres, 0.01));
                output.height = input.uv.y; // walls: 0 at the ground .. 1 at the top
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.positionXZ = input.positionOS.xz;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                // Near the user: the real world; farther: the box.
                float2 toPoint = input.positionWS.xz - _WorldSpaceCameraPos.xz;
                float distance = length(toPoint);
                half alpha = smoothstep(_NearRadius - max(_NearFade, 0.01), _NearRadius, distance);

                // Seen from outside: fade towards the edges of the sides the user stands outside of (metres).
                float2 camera = TransformWorldToObject(_WorldSpaceCameraPos).xz;
                float2 p = input.positionXZ;
                float4 beyond = float4(_Box.x - camera.x, camera.x - _Box.z, _Box.y - camera.y, camera.y - _Box.w);
                float4 fromEdge = float4(p.x - _Box.x, _Box.z - p.x, p.y - _Box.y, _Box.w - p.y);
                float4 gate = smoothstep(0.0, 2.0, beyond * _MetresPerUnit);
                float4 edge = lerp(1.0, smoothstep(0.0, max(_EdgeFade, 0.01), fromEdge * _MetresPerUnit), gate);
                alpha *= edge.x * edge.y * edge.z * edge.w;

                half3 colour;
                if (_Sky > 0.5)
                {
                    // A clear sky, paler at the horizon; not lit, like the real one.
                    colour = lerp(_HorizonColor.rgb, _ZenithColor.rgb, pow(saturate(input.height), 0.8));
                    alpha *= 1.0h - smoothstep(1.0h - _TopFade, 1.0h, input.height);
                }
                else
                {
                    // Pavement, lit by the scene's light and ambient like the academy (diffuse only; its shadows
                    // come from the shadow catcher above it).
                    half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.tileUV).rgb * _BaseColor.rgb;
                    half3 n = normalize(input.normalWS);
                    Light light = GetMainLight();
                    half3 lit = SampleSH(n) + light.color * saturate(dot(n, light.direction));
                    colour = albedo * lit;
                }
                return half4(colour, alpha * _BaseColor.a);
            }
            ENDHLSL
        }
    }
}

// The "Then" plate of the Then & Now photo, second pass (Graphics.Blit from EngraveSource's texture): draws the
// academy as a one-colour engraving, ink on paper (docs/Design.md).
// - Tone: ruled horizontal lines that thicken as the surface darkens; diagonals cross them in deeper shade, and a
//   second set of diagonals in the darkest parts. The sky stays bare paper.
// - Contours: a heavier line along the outer edge of the building (as an engraver cuts it), finer lines where
//   the surface folds (a change of direction) or steps back (a jump in distance).
// Sizes are in pixels of the plate (ThenPlate renders it about 1600 px wide).
Shader "Hidden/TheArchOfTime/EngraveFilter"
{
    Properties
    {
        _MainTex ("Source (EngraveSource)", 2D) = "black" {}
        _Paper ("Paper", Color) = (0.9, 0.87, 0.8, 1)
        _Ink ("Ink", Color) = (0.13, 0.1, 0.09, 1)
        _LinePeriod ("Line spacing (px)", Float) = 7
        _ToneLow ("Tone drawn as full ink", Float) = 0.05
        _ToneHigh ("Tone left as paper", Float) = 0.9
        _ContourWidth ("Outer contour width (px)", Float) = 2.5
        _DepthEdge ("Fold line: relative distance jump", Float) = 0.04
        _NormalEdge ("Fold line: change of direction", Float) = 0.35
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZTest Always
        ZWrite Off
        Cull Off

        Pass
        {
            Name "EngraveFilter"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            // sampler_PointClamp comes from Core.hlsl.
            float4 _MainTex_TexelSize;
            half4 _Paper;
            half4 _Ink;
            float _LinePeriod;
            float _ToneLow;
            float _ToneHigh;
            float _ContourWidth;
            float _DepthEdge;
            float _NormalEdge;

            static const float Background = 0.999; // G at or above this: nothing was drawn there

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            float4 Fetch(float2 uv, float2 pixels)
            {
                return SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_PointClamp, uv + pixels * _MainTex_TexelSize.xy, 0);
            }

            // Ink of one set of parallel lines: 'cover' = share of each period inked (0 .. 1); soft by 1 px.
            float Lines(float2 pixel, float2 direction, float cover)
            {
                float halfWidth = 0.5 * cover * _LinePeriod;
                float offset = abs(frac(dot(pixel, direction) / _LinePeriod + 0.5) - 0.5) * _LinePeriod;
                float ink = 1.0 - smoothstep(halfWidth - 0.6, halfWidth + 0.6, offset);
                return ink * saturate(halfWidth * 2.0); // no faint line where there is no shade
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                float2 pixel = uv * _MainTex_TexelSize.zw;
                float4 centre = Fetch(uv, 0);
                bool building = centre.g < Background;

                // Outer contour: inside the building, near a pixel where nothing was drawn.
                float contour = 0;
                if (building)
                {
                    int reach = (int)ceil(_ContourWidth);
                    for (int y = -reach; y <= reach; y++)
                        for (int x = -reach; x <= reach; x++)
                        {
                            float2 near = float2(x, y);
                            if (dot(near, near) > _ContourWidth * _ContourWidth) continue;
                            if (Fetch(uv, near).g >= Background) contour = 1;
                        }
                }

                // Fold lines (inside the building): Sobel on the distance (relative) and on the direction.
                float fold = 0;
                if (building)
                {
                    float4 n[9];
                    int i = 0;
                    for (int y = -1; y <= 1; y++)
                        for (int x = -1; x <= 1; x++)
                            n[i++] = Fetch(uv, float2(x, y));
                    float3 gx = (n[2].gba + 2 * n[5].gba + n[8].gba) - (n[0].gba + 2 * n[3].gba + n[6].gba);
                    float3 gy = (n[6].gba + 2 * n[7].gba + n[8].gba) - (n[0].gba + 2 * n[1].gba + n[2].gba);
                    float depthJump = length(float2(gx.x, gy.x)) / max(0.001, centre.g);
                    float turn = length(float4(gx.yz, gy.yz));
                    fold = max(smoothstep(_DepthEdge, _DepthEdge * 1.5, depthJump),
                               smoothstep(_NormalEdge, _NormalEdge * 1.5, turn));
                }

                // Tone as ruled lines (0 = full ink .. 1 = paper).
                float hatch = 0;
                if (building)
                {
                    float t = saturate((centre.r - _ToneLow) / max(0.001, _ToneHigh - _ToneLow));
                    hatch = Lines(pixel, float2(0, 1), saturate((1.0 - t) * 0.8));
                    hatch = max(hatch, Lines(pixel, float2(0.7071, 0.7071), saturate((0.5 - t) / 0.5) * 0.6));
                    hatch = max(hatch, Lines(pixel, float2(0.7071, -0.7071), saturate((0.22 - t) / 0.22) * 0.6));
                }

                float ink = saturate(max(max(contour, fold), hatch));
                return lerp(_Paper, _Ink, ink);
            }
            ENDHLSL
        }
    }
}

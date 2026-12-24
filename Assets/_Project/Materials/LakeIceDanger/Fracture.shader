Shader "Project3DGP/Lake/Fracture"
{
    Properties
    {
        _DepthColor ("Deep ice", Color) = (0.025, 0.18, 0.31, 1)
        _LipColor ("Glacial edge", Color) = (0.38, 0.82, 0.97, 1)
        _FrostColor ("Frost", Color) = (0.94, 0.99, 1, 1)
        [PerRendererData] _Reveal ("Fracture length", Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-10" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _DepthColor, _LipColor, _FrostColor;
                float _Reveal;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 ground : TEXCOORD1;
            };

            Varyings Vert(float3 positionOS : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(positionOS);
                o.positionCS = TransformWorldToHClip(world);
                o.ground = world.xz;
                o.uv = uv;
                return o;
            }

            // Stationary, faceted refraction and chips. Moving the tip never moves existing detail.
            float hash(float2 p)
            {
                float3 q = frac(p.xyx * float3(.1031, .1030, .0973));
                q += dot(q, q.yzx + 33.33);
                return frac((q.x + q.y) * q.z);
            }

            float noise2(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                return lerp(lerp(hash(i),hash(i + float2(1,0)),f.x),
                            lerp(hash(i + float2(0,1)),hash(i + 1),f.x),f.y);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float tip = _Reveal - i.uv.x;
                float ridge = noise2(i.ground * 4.6);
                float grain = noise2(i.ground * 27.0);
                float side = 2.0 * i.uv.y - 1.0 + (ridge - .5) * .48 + (grain - .5) * .15;
                float d = abs(side);
                float aa = clamp(fwidth(side) * .52, .01, .65);
                float taper = smoothstep(0, .075, tip);
                float chips = noise2(i.ground * 89.0);
                float fissure = (.08 + .17 * ridge + .065 * grain) * taper;
                float frost = (.38 + .37 * grain + .22 * chips) * taper;
                float seam = smoothstep(fissure - aa, fissure + aa, d);
                float lip = saturate((d - fissure) / max(.01, frost - fissure));
                float glint = smoothstep(-.1, .25, side + (grain - .5) * .36);
                half3 rim = lerp(_LipColor.rgb, _FrostColor.rgb, glint * (.7 + .3 * chips));
                half3 depth = lerp(_DepthColor.rgb, _LipColor.rgb,
                    (.08 + .22 * grain) * saturate(d / max(.01, fissure)));
                half3 color = lerp(depth, rim, seam);
                // Sharp broken lip against a darker crevice, dissolving into the underlying ice texture.
                float coverage = 1 - smoothstep(frost - aa, frost + aa, d);
                float scattering = (1 - lip) * (.45 + .5 * chips) + .15 * grain;
                float alpha = coverage * lerp(.96, scattering, seam) * saturate(tip * 80);
                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
}

Shader "Project3DGP/Lake/Twilight"
{
    Properties
    {
        _Horizon ("Horizon", Color) = (0.54, 0.68, 0.88, 1)
        _Zenith ("Zenith", Color) = (0.055, 0.08, 0.23, 1)
        _Curtain ("Polar light", Color) = (0.19, 0.7, 0.73, 1)
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Horizon, _Zenith, _Curtain;
            CBUFFER_END

            struct Varyings { float4 clip : SV_POSITION; float3 ray : TEXCOORD0; };

            Varyings Vert(float3 position : POSITION)
            {
                Varyings o;
                o.clip = TransformObjectToHClip(position);
                o.ray = position;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 d = normalize(i.ray);
                float h = saturate(d.y);
                half3 sky = lerp(_Zenith.rgb, _Horizon.rgb, exp2(-7.5*h));

                // Work in direction space so the ribbons join across all six skybox faces.
                float u = 4*d.x + 3*d.z;
                float fold = u + 0.28*sin(3*u + d.z*7);
                float above = h - (0.28 + 0.09*sin(fold) + 0.042*sin(3*fold));
                float veil = smoothstep(-0.018, 0.035, above) * exp2(-12*max(0,above));
                float rays = 0.8 + 0.12*sin(53*fold) + 0.08*sin(123*fold);
                sky += _Curtain.rgb * veil * rays * (0.33 + 0.18*sin(2*u));

                float3 grid = d * 95;
                float seed = frac(sin(dot(floor(grid), float3(41.7, 83.1, 13.9))) * 4367.5);
                float star = 1 - smoothstep(0.025, 0.125, length(frac(grid)-0.5));
                sky += star * step(0.84, seed) * smoothstep(0.08, 0.46, h);
                float moon = distance(d, normalize(float3(-0.42, 0.34, 1)));
                sky += half3(0.7, 0.87, 1) * (1.8*(1-smoothstep(0.046, 0.048, moon)) + 0.38*exp2(-13*moon));
                return half4(sky,1);
            }
            ENDHLSL
        }
    }
}

Shader "Project3DGP/Lake/Meltwater"
{
    Properties
    {
        [PerRendererData] _RippleTime ("Seconds from impact", Float) = -1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _RippleTime;
            CBUFFER_END

            struct Varyings
            {
                float4 clip : SV_POSITION;
                float2 p : TEXCOORD0;
            };

            Varyings Vert(float3 p : POSITION)
            {
                Varyings o;
                o.clip = TransformObjectToHClip(p);
                o.p = p.xz * length(TransformObjectToWorldDir(float3(1,0,0), false));
                return o;
            }

            float Hash(float2 p)
            {
                float3 q = frac(p.xyx * float3(0.1031,0.1030,0.0973));
                q += dot(q, q.yzx + 33.33);
                return frac((q.x + q.y) * q.z);
            }

            float Swell(float2 p)
            {
                float2 a = floor(p);
                float2 b = smoothstep(0,1,frac(p));
                return lerp(lerp(Hash(a), Hash(a+float2(1,0)), b.x),
                    lerp(Hash(a+float2(0,1)), Hash(a+1), b.x), b.y);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 p = i.p;
                float t = _RippleTime;
                float drift = Swell(p*float2(3,6) + float2(t,-t)) - 0.5;
                float chop = Swell(p*float2(9,18) + drift*1.6 + t*1.3);
                float bubbles = Swell(p*48 - t*4 + chop*2);
                float r = length(p) + drift*0.15 + (chop - 0.5)*0.07;
                float wave = r - max(0,t)*1.58;
                float wake = step(0,t) * (1-smoothstep(0.25,1.7,t));
                float crest = 1-smoothstep(0.008,0.065,abs(wave));
                float secondary = 1-smoothstep(0.005,0.04,abs(wave + 0.32 + drift*0.06));
                float froth = (1-smoothstep(0.03,0.42,abs(wave))) * smoothstep(0.68,1.03,bubbles + chop*0.45);
                half3 water = lerp(half3(0.002,0.016,0.044), half3(0.013,0.135,0.2), smoothstep(0.1,2.1,r));
                water += half3(0.04,0.13,0.18) * (chop*chop + drift*0.25);
                water += half3(0.54,0.88,1) * wake * ((crest + secondary*0.55)*chop + froth*0.77);
                return half4(water,1);
            }
            ENDHLSL
        }
    }
}

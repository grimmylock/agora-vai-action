// The height shadows (GameCore/HeightShadowView.cs): darkens each map pixel by the share of its light that something standing in the way keeps off it.
// Works in map px, y down. The walk toward a light is WorldArt.Sees, kept the same by hand. Unlit and without a LightMode tag, as AgoraSunShadow.
Shader "Agora/HeightShadow"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off Blend DstColor Zero
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Floor); TEXTURE2D(_Screen); SAMPLER(hs_linear_clamp_sampler);
            float4 _Window, _Counts, _LA[8], _LB[8], _LC[8], _Units[16];
            struct A { float4 p : POSITION; };
            struct V { float4 p : SV_POSITION; float2 m : TEXCOORD0; };
            V vert(A a) { V v; v.p = TransformObjectToHClip(a.p.xyz); float3 w = TransformObjectToWorld(a.p.xyz); v.m = float2(w.x, -w.y) * 16.0; return v; }

            // one ray to a point of the light; "off" (0..1 of a step) staggers the rays' samples, so the steps do not show as streaks
            float Sees(float3 p, float3 l, float off)
            {
                float2 d = l.xy - p.xy; float len = length(d), step = max(1.5, len / 48.0);
                [loop] for (float t = 2.0 + off * step; t < len - 10.0; t += step)
                {
                    float k = t / len; float2 q = (p.xy + d * k - _Window.xy) / _Window.zw;
                    if (any(q < 0.0) || any(q > 1.0)) continue;
                    if (SAMPLE_TEXTURE2D_LOD(_Floor, hs_linear_clamp_sampler, q, 0).r * 255.0 > max(p.z, lerp(p.z, l.z, k)) + 3.0) return 0.0;
                }
                return 1.0;
            }

            half4 frag(V v) : SV_Target
            {
                float2 m = floor(v.m) + 0.5;
                float z = LOAD_TEXTURE2D(_Screen, int2(m - _Window.xy)).r * 255.0;
                float3 p = z > 1.5 ? float3(m.x, m.y + z + 2.0, z) : float3(v.m, 0.0);   // the floor at screen resolution; a raised pixel just south of its own footprint
                for (int i = 0; i < (int)_Counts.y && z > 1.5; i++)   // someone standing in front of a raised thing is lit where they stand, not as the thing behind (never on the floor: a box of it would show)
                {
                    float2 u = _Units[i].xy;
                    if (abs(m.x - u.x) < 6.0 && m.y <= u.y && m.y > u.y - 20.0 && u.y >= p.y - 3.0) p = float3(m.x, u.y, u.y - m.y);
                }
                float all = _Counts.z, got = _Counts.z;
                for (int i = 0; i < (int)_Counts.x; i++)
                {
                    float2 from = m - _LA[i].xy; float dist = length(from);
                    if (dist >= _LC[i].y) continue;
                    float w = _LA[i].w * pow(saturate((_LC[i].y - dist) / max(1.0, _LC[i].y - _LC[i].x)), 1.5);
                    if (_LB[i].z > -0.99) w *= smoothstep(_LB[i].z, _LB[i].w, dot(from / max(dist, 0.001), _LB[i].xy));
                    if (w <= 0.001) continue;
                    float3 l = _LA[i].xyz;
                    float2 to = l.xy - p.xy; float2 side = float2(-to.y, to.x) / max(length(to), 0.001);
                    float see = 0.0;
                    [unroll] for (int r = 0; r < 6; r++) see += Sees(p, float3(l.xy + side * (r * 1.8 - 4.5), l.z), r / 6.0);   // a light 9 px wide: edges soften with distance
                    see /= 6.0;
                    all += w; got += w * lerp(0.15, 1.0, see);
                }
                float f = got / max(all, 0.001);
                return half4(f, f, f, 1.0);
            }
            ENDHLSL
        }
    }
}

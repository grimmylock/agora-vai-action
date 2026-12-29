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

            // one ray to a point of the light
            float Sees(float3 p, float3 l)
            {
                float2 d = l.xy - p.xy; float len = length(d), step = max(1.5, len / 48.0);
                [loop] for (float t = 2.0; t < len - 10.0; t += step)
                {
                    float k = t / len; float2 q = (p.xy + d * k - _Window.xy) / _Window.zw;
                    if (any(q < 0.0) || any(q > 1.0)) continue;
                    if (SAMPLE_TEXTURE2D_LOD(_Floor, hs_linear_clamp_sampler, q, 0).r * 255.0 > max(p.z, lerp(p.z, l.z, k)) + 3.0) return 0.0;
                }
                return 1.0;
            }

            // people between the pixel and the light: round posts 18 px high (not the one this pixel is on, not whoever holds the light)
            float Past(float3 p, float3 l, int self)
            {
                float2 d = l.xy - p.xy; float len2 = max(dot(d, d), 1.0), got = 1.0;
                for (int i = 0; i < (int)_Counts.y; i++)
                {
                    float2 u = _Units[i].xy - float2(0.0, 2.0);
                    if (i == self || distance(u, l.xy) < 12.0) continue;
                    float k = dot(u - p.xy, d) / len2;
                    if (k <= 0.0 || k >= 1.0 || lerp(p.z, l.z, k) > 18.0) continue;
                    got = min(got, smoothstep(3.0, 6.0, distance(p.xy + d * k, u)));
                }
                return got;
            }

            half4 frag(V v) : SV_Target
            {
                float2 m = floor(v.m) + 0.5;
                float z = LOAD_TEXTURE2D(_Screen, int2(m - _Window.xy)).r * 255.0;
                float3 p = z > 1.5 ? float3(m.x, m.y + z + 2.0, z) : float3(v.m, 0.0);   // the floor at screen resolution; a raised pixel just south of its own footprint
                int self = -1;
                for (int i = 0; i < (int)_Counts.y; i++)   // someone standing in front of what is drawn here
                {
                    float2 u = _Units[i].xy;
                    if (abs(m.x - u.x) < 7.0 && m.y <= u.y && m.y > u.y - 22.0 && u.y >= p.y - 3.0) { p = float3(m.x, u.y, u.y - m.y); self = i; }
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
                    [unroll] for (int r = 0; r < 4; r++) see += Sees(p, float3(l.xy + side * (r * 3.0 - 4.5), l.z));   // a light 9 px wide: edges soften with distance
                    see *= 0.25 * Past(p, l, self);
                    all += w; got += w * lerp(0.15, 1.0, see);
                }
                float f = got / max(all, 0.001);
                return half4(f, f, f, 1.0);
            }
            ENDHLSL
        }
    }
}

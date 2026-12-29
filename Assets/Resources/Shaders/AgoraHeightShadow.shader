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
            TEXTURE2D(_Floor); TEXTURE2D(_Screen);
            float4 _Window, _Counts, _LA[8], _LB[8], _LC[8], _Units[16];
            struct A { float4 p : POSITION; };
            struct V { float4 p : SV_POSITION; float2 m : TEXCOORD0; };
            V vert(A a) { V v; v.p = TransformObjectToHClip(a.p.xyz); float3 w = TransformObjectToWorld(a.p.xyz); v.m = float2(w.x, -w.y) * 16.0; return v; }

            float Sees(float3 p, float3 l)
            {
                float2 d = l.xy - p.xy; float len = length(d), step = max(1.0, len / 64.0);
                [loop] for (float t = 2.0; t < len - 10.0; t += step)
                {
                    float k = t / len; int2 q = int2(floor(p.xy + d * k - _Window.xy));
                    if (q.x < 0 || q.y < 0 || q.x >= (int)_Window.z || q.y >= (int)_Window.w) continue;
                    if (LOAD_TEXTURE2D(_Floor, q).r * 255.0 > p.z + (l.z - p.z) * k + 1.5) return 0.0;
                }
                return 1.0;
            }

            half4 frag(V v) : SV_Target
            {
                float2 m = floor(v.m) + 0.5;
                float z = LOAD_TEXTURE2D(_Screen, int2(m - _Window.xy)).r * 255.0;
                float3 p = float3(m.x, m.y + z, z);
                for (int i = 0; i < (int)_Counts.y; i++)   // someone standing in front of what is drawn here
                {
                    float2 u = _Units[i].xy;
                    if (abs(m.x - u.x) < 7.0 && m.y <= u.y && m.y > u.y - 22.0 && u.y >= p.y - 1.0) p = float3(m.x, u.y, u.y - m.y);
                }
                float all = _Counts.z, got = _Counts.z;
                for (int i = 0; i < (int)_Counts.x; i++)
                {
                    float2 from = m - _LA[i].xy; float dist = length(from);
                    if (dist >= _LC[i].y) continue;
                    float w = _LA[i].w * pow(saturate((_LC[i].y - dist) / max(1.0, _LC[i].y - _LC[i].x)), 1.5);
                    if (_LB[i].z > -0.99) w *= smoothstep(_LB[i].z, _LB[i].w, dot(from / max(dist, 0.001), _LB[i].xy));
                    if (w <= 0.001) continue;
                    all += w; got += w * lerp(0.15, 1.0, Sees(p, _LA[i].xyz));
                }
                float f = got / max(all, 0.001);
                return half4(f, f, f, 1.0);
            }
            ENDHLSL
        }
    }
}

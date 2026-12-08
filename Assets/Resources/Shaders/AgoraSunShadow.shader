// The sun's cast shadows (GameCore/SunShadowView.cs): the atlas sprite's alpha, sheared onto the ground, tinted by _Color (rgb = shadow colour, a = sun strength) and a per-vertex fall-off.
// Unlit on purpose (no LightMode tag: the 2D renderer draws it as an unlit pass). The stencil lets each pixel be darkened once where shadows overlap; without a stencil buffer it passes always.
Shader "Agora/SunShadow"
{
    Properties { _MainTex ("Atlas", 2D) = "white" {} _Color ("Shadow", Color) = (0.1,0.09,0.16,0.85) }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            Stencil { Ref 1 Comp NotEqual Pass Replace }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial) float4 _Color; CBUFFER_END
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; float2 f : TEXCOORD1; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float2 f : TEXCOORD1; };
            V vert(A a) { V v; v.p = TransformObjectToHClip(a.p.xyz); v.uv = a.uv; v.f = a.f; return v; }
            half4 frag(V v) : SV_Target
            {
                half a = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, v.uv).a;
                if (a < 0.5h) discard;   // hard silhouette: the stencil needs a pixel to be in or out
                return half4(_Color.rgb, _Color.a * v.f.x);
            }
            ENDHLSL
        }
    }
}

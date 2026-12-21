// A slow green aurora, drawn additively after the fogged world: on a dome around the camera, or (_REFLECTED) as what black water gives back of it.
Shader "Unwritten/Aurora"
{
    Properties { _Strength("Strength (nits)", Float) = 1 _Ripple("Ripple", Float) = .02 [Toggle(_REFLECTED)] _Reflected("Reflected", Float) = 0 }
    HLSLINCLUDE
    #pragma target 4.5
    #pragma only_renderers d3d11 d3d12 vulkan
    #pragma multi_compile_instancing
    #pragma shader_feature_local _REFLECTED
    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
    float4 _UMAurora;   // time, level
    float _Strength, _Ripple;
    struct A { float3 p : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
    struct V { float4 cs : SV_POSITION; float3 rel : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
    V Vert(A i)
    {
        V o; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    #ifdef _REFLECTED
        o.rel = TransformObjectToWorld(i.p);            // camera-relative
    #else
        o.rel = normalize(i.p) * 820;
    #endif
        o.cs = TransformWorldToHClip(o.rel); return o;
    }
    float H(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
    float H3(float3 p) { p = frac(p * float3(.1031, .1030, .0973)); p += dot(p, p.yxz + 33.33); return frac((p.x + p.y) * p.z); }
    float N(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(H(i), H(i + float2(1, 0)), f.x), lerp(H(i + float2(0, 1)), H(i + 1), f.x), f.y); }
    float3 Sky(float3 d, float2 px, int steps)
    {
        float t = _UMAurora.x; float3 col = 0; if (d.y < .015) return 0; float dith = H(px * .317 + frac(t) * 7);
        for (int k = 0; k < steps; k++)
        {
            float h = (k + dith) / steps; float2 q = d.xz / (d.y + .12) * (1 + h * .55) * 1.5; q.x += t * .012;
            float2 w = q + float2(N(q * .7 + t * .02), N(q * .7 + 9.1 - t * .017)) * 1.9; float band = 1 - abs(N(float2(w.x * .32, w.y * .9)) * 2 - 1); band = pow(saturate(band), 9);
            float ray = .55 + .45 * N(float2(w.x * 7 + w.y * 2, t * .12)); float patchy = smoothstep(.32, .75, N(q * .28 + t * .009));
            float prof = smoothstep(0, .12, h) * exp(-h * 3.1); col += band * ray * patchy * prof * lerp(float3(.12, 1, .42), float3(.22, .42, .62), saturate(h * 1.3));
        }
        return col / steps * 9 * _UMAurora.y * smoothstep(.015, .28, d.y);
    }
    float4 Frag(V i) : SV_Target
    {
        float3 d = normalize(i.rel), c;
    #ifdef _REFLECTED
        float3 w = GetAbsolutePositionWS(i.rel); float t = _UMAurora.x; float2 r = float2(N(w.xz * 1.7 + t * .5) - .5 + (N(w.xz * .35 - t * .2) - .5), N(w.xz * 1.9 - t * .43) - .5 + (N(w.xz * .4 + t * .23) - .5)) * _Ripple;
        float3 n = normalize(float3(r.x, 1, r.y)); float f = .02 + .98 * pow(1 - saturate(-d.y), 5); d = reflect(d, n); d.y = abs(d.y); c = Sky(d, i.cs.xy, 7) * f * exp(-length(i.rel) * .008);
    #else
        // stars in cells of direction space: no angle that wraps, so no line where the sky is cut
        c = Sky(d, i.cs.xy, 14); float3 s = d * 150, g = floor(s); float a = H3(g), b = H3(g + 17.3); float3 o = frac(s) - .5 - (float3(H3(g + 3.1), H3(g + 5.7), H3(g + 8.9)) - .5) * .6; o -= dot(o, d) * d;
        c += step(.982, a) * smoothstep(.09, .02, length(o)) * (.25 + b * b) * .8 * smoothstep(.05, .4, d.y) * float3(.8, .9, 1);
    #endif
        return float4(c * _Strength * GetCurrentExposureMultiplier(), 1);
    }
    ENDHLSL
    SubShader
    {
        Tags { "RenderPipeline" = "HDRenderPipeline" "RenderType" = "HDUnlitShader" "Queue" = "Transparent-60" }
        Pass { Name "ForwardOnly" Tags { "LightMode" = "ForwardOnly" } Blend One One ZWrite Off ZTest LEqual Cull Off HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            ENDHLSL }
    }
}

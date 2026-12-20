// LitData plus vertex wind. Included where HDRP/Lit includes LitData.hlsl, so shadows, depth and motion vectors all bend alike.
// Conifers: colour R = branch phase, G = sway along the branch, B = height. _WIND_HEIGHT: ground plants, sway from object height.
float _UMSnow;   // 0..1, global (set by WindController)
#define GetSurfaceAndBuiltinData UMLit_GetSurfaceAndBuiltinData
#include "Packages/com.unity.render-pipelines.high-definition/Runtime/Material/Lit/LitData.hlsl"
#undef GetSurfaceAndBuiltinData
// Light rarely reaches the inside of a crown. (_Anisotropy * 10) (unused by these materials) holds the crown radius; 0 = ground plant.
void GetSurfaceAndBuiltinData(FragInputs input, float3 V, inout PositionInputs posInput, out SurfaceData surfaceData, out BuiltinData builtinData)
{
    UMLit_GetSurfaceAndBuiltinData(input, V, posInput, surfaceData, builtinData);
    float3 p = TransformWorldToObject(posInput.positionWS); float ao;
    if (_Anisotropy > .03) { float r = length(p.xz) / (_Anisotropy * 10), up = p.y / ((_Anisotropy * 10) * 6.5); ao = lerp(.16, 1, saturate(max(r * r, (up - .72) * 3.2))) * lerp(.55, 1, saturate(up * 1.4)); }
    else ao = lerp(.35, 1, saturate(p.y * 2.6 + .1));
    float3 root = GetAbsolutePositionWS(TransformObjectToWorld(float3(0, 0, 0))); float seed = frac(sin(dot(root.xz, float2(12.99, 78.23))) * 437.5);
    float l = dot(surfaceData.baseColor, float3(.3, .59, .11)); surfaceData.baseColor = lerp(l.xxx, surfaceData.baseColor, .72) * lerp(float3(1.12, 1, .74), float3(.92, 1, .88), seed) * lerp(.72, 1.12, frac(seed * 7.3)) * lerp(.5, 1, ao);
    // snow lies on whatever faces the sky and has not been sheltered; needles poke through where it is thin
    float3 w = GetAbsolutePositionWS(posInput.positionWS); float grain = frac(sin(dot(floor(w * 90), float3(12.99, 78.2, 37.7))) * 4375.5), lump = sin(w.x * 5.1 + w.z * 2.3) * sin(w.z * 6.7 - w.x * 1.9 + w.y * 3.1);
    float crown = _Anisotropy > .03 ? saturate(ao * 1.25) : 1, sn = smoothstep(.12, .62, surfaceData.normalWS.y + lump * .16 + (grain - .5) * .22) * crown * _UMSnow * _IridescenceMask;   // 0 indoors
    surfaceData.baseColor = lerp(surfaceData.baseColor, float3(.70, .76, .84), sn); surfaceData.perceptualSmoothness = lerp(surfaceData.perceptualSmoothness, .32, sn);
    surfaceData.ambientOcclusion *= ao; surfaceData.specularOcclusion *= ao;
}
#define HAVE_MESH_MODIFICATION
float4 _UMWind;   // xz direction, y gust speed, w strength (set by WindController)

AttributesMesh ApplyMeshModification(AttributesMesh input, float3 timeParameters)
{
    if (_Anisotropy < -.5) return input;   // stone, logs, stumps, anything indoors: rigid
    float t = timeParameters.x; float4x4 o2w = GetObjectToWorldMatrix();
    float3 root = GetAbsolutePositionWS(float3(o2w._m03, o2w._m13, o2w._m23)); float2 dir = _UMWind.xz;
    float gust = .55 + .45 * sin(dot(root.xz, dir) * .07 - t * .55 * _UMWind.y) * sin(dot(root.xz, float2(-dir.y, dir.x)) * .05 + t * .23);
    float seed = frac(dot(root.xz, float2(.137, .291))) * 6.28;
#ifdef _WIND_HEIGHT
    float h = saturate(input.positionOS.y * .9); float w = h * h * .22; float ph = seed + dot(input.positionOS.xz, float2(3.1, 2.3));
    float3 off = float3(dir.x, 0, dir.y) * (w * (gust * .8 + .35 * sin(t * 2.1 + ph))); off.y -= w * .25 * gust;
#else
    #if defined(ATTRIBUTES_NEED_COLOR)
    float3 c = input.color.rgb;
    #else
    float3 c = 0;
    #endif
    float trunk = c.b * c.b * .42; float ph = c.r * 6.28 + seed;
    float3 off = float3(dir.x, 0, dir.y) * (trunk * (gust * .7 + .3 * sin(t * .8 + seed)));
    off.y += c.g * .13 * sin(t * 1.35 + ph) * (.4 + gust); off.xz += dir.yx * float2(-1, 1) * (c.g * .05 * sin(t * 1.9 + ph * 1.7) * gust);
#endif
    input.positionOS += mul((float3x3)GetWorldToObjectMatrix(), off * _UMWind.w);
    return input;
}

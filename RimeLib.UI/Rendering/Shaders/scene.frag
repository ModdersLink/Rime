#version 450

// Scene meshes in the viewport's render mode (flags.x): 0 unlit (vertex colour), 1 flat (diffuse texture),
// 2 textured (diffuse with its alpha cut out, and the normal map). Every mode is shaded by a two-sided
// light at the camera; vertices without a normal (lines, such as the grid) aren't shaded.
// Material flags (flags.y): 1 has a diffuse map, 2 has a normal map, 4 the diffuse alpha is cut out,
// 8 the normal map keeps X in alpha ("DXT5nm") rather than red.
layout(set = 0, binding = 0) uniform sampler2D diffuseMap;
layout(set = 0, binding = 1) uniform sampler2D normalMap;

layout(push_constant) uniform PushConstants
{
    mat4 viewProjection;
    vec4 cameraForward;
    uvec4 flags;
} pc;

layout(location = 0) in vec3 inNormal;
layout(location = 1) in vec3 inColor;
layout(location = 2) in float inOpacity;
layout(location = 3) in vec2 inTexCoord;
layout(location = 4) in vec3 inWorldPosition;

layout(location = 0) out vec4 outColor;

void main()
{
    if (dot(inNormal, inNormal) < 1e-8)
    {
        outColor = vec4(inColor, inOpacity);
        return;
    }

    uint mode = pc.flags.x;
    uint material = pc.flags.y;

    // Derivatives first, while every pixel of the quad is still running.
    vec3 dp1 = dFdx(inWorldPosition);
    vec3 dp2 = dFdy(inWorldPosition);
    vec2 duv1 = dFdx(inTexCoord);
    vec2 duv2 = dFdy(inTexCoord);

    vec3 albedo = inColor;
    if (mode >= 1u && (material & 1u) != 0u)
    {
        vec4 diffuse = texture(diffuseMap, inTexCoord);
        if (mode == 2u && (material & 4u) != 0u && diffuse.a < 0.5)
            discard;
        albedo = diffuse.rgb;
    }

    vec3 n = normalize(inNormal);
    if (mode == 2u && (material & 2u) != 0u)
    {
        // The tangent frame from the screen-space derivatives of position and texture coordinate
        // (Schüler's cotangent frame), so meshes need no tangents and mirrored UVs work.
        vec4 texel = texture(normalMap, inTexCoord);
        vec2 xy = ((material & 8u) != 0u ? texel.ag : texel.rg) * 2.0 - 1.0;
        vec3 local = vec3(xy, sqrt(max(0.0, 1.0 - dot(xy, xy))));

        vec3 dp2perp = cross(dp2, n);
        vec3 dp1perp = cross(n, dp1);
        vec3 t = dp2perp * duv1.x + dp1perp * duv2.x;
        vec3 b = dp2perp * duv1.y + dp1perp * duv2.y;
        float scale = max(dot(t, t), dot(b, b));
        if (scale > 1e-20)
        {
            scale = inversesqrt(scale);
            vec3 bumped = mat3(t * scale, b * scale, n) * local;
            if (dot(bumped, bumped) > 1e-8)
                n = normalize(bumped);
        }
    }

    float light = abs(dot(n, normalize(pc.cameraForward.xyz)));
    outColor = vec4(albedo * (0.25 + 0.75 * light), inOpacity);
}

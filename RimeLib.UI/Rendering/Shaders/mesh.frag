#version 450

layout(location = 0) in vec3 inNormal;
layout(location = 1) in vec3 inColor;
layout(location = 2) in float inOpacity;

layout(location = 0) out vec4 outColor;

void main()
{
    // Vertices without a normal (lines, such as the grid) are drawn unlit.
    if (dot(inNormal, inNormal) < 1e-8)
    {
        outColor = vec4(inColor, inOpacity);
        return;
    }

    // Two-sided headlight: the light sits at the camera, which looks down -Z in view space.
    float diffuse = abs(normalize(inNormal).z);
    outColor = vec4(inColor * (0.25 + 0.75 * diffuse), inOpacity);
}

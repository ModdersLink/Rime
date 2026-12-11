#version 450

layout(set = 0, binding = 0) uniform sampler2D selectionMask;

layout(push_constant) uniform PushConstants
{
    vec4 color;
    int width; // in pixels
} pc;

layout(location = 0) out vec4 outColor;

// Draws the outline on pixels just outside the selection: not selected themselves, but within `width`
// pixels of one that is. Everything else is left as the scene pass drew it.
void main()
{
    ivec2 size = textureSize(selectionMask, 0);
    ivec2 pixel = ivec2(gl_FragCoord.xy);

    if (texelFetch(selectionMask, pixel, 0).r > 0.5)
        discard;

    for (int y = -pc.width; y <= pc.width; y++)
    {
        for (int x = -pc.width; x <= pc.width; x++)
        {
            if (x * x + y * y > pc.width * pc.width)
                continue;

            ivec2 neighbour = clamp(pixel + ivec2(x, y), ivec2(0), size - 1);
            if (texelFetch(selectionMask, neighbour, 0).r > 0.5)
            {
                outColor = pc.color;
                return;
            }
        }
    }

    discard;
}

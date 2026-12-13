#version 450

// Non-instanced meshes (the gizmo overlay); scene objects use mesh_instanced.vert.
// Matrices come from System.Numerics (row-vector convention, row-major in memory). GLSL reads
// them column-major, i.e. transposed, which turns v * M into M * v: no transpose is needed.
layout(push_constant) uniform PushConstants
{
    mat4 modelViewProjection;
    mat4 modelView;
} pc;

layout(location = 0) in vec3 inPosition;
layout(location = 1) in vec3 inNormal;
layout(location = 2) in vec3 inColor;

layout(location = 0) out vec3 outNormal;
layout(location = 1) out vec3 outColor;
layout(location = 2) out float outOpacity;

void main()
{
    gl_Position = pc.modelViewProjection * vec4(inPosition, 1.0);
    outNormal = mat3(pc.modelView) * inNormal;
    outColor = inColor;
    outOpacity = 1.0;
}

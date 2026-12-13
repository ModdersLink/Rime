#version 450

// Instanced scene meshes: each instance brings its model matrix (System.Numerics rows, read as GLSL
// columns, i.e. transposed, like the matrices in mesh.vert) and its opacity.
layout(push_constant) uniform PushConstants
{
    mat4 viewProjection;
    mat4 view;
} pc;

layout(location = 0) in vec3 inPosition;
layout(location = 1) in vec3 inNormal;
layout(location = 2) in vec3 inColor;
layout(location = 3) in vec4 inModel0;
layout(location = 4) in vec4 inModel1;
layout(location = 5) in vec4 inModel2;
layout(location = 6) in vec4 inModel3;
layout(location = 7) in vec4 inInstance; // x: opacity

layout(location = 0) out vec3 outNormal;
layout(location = 1) out vec3 outColor;
layout(location = 2) out float outOpacity;

void main()
{
    mat4 model = mat4(inModel0, inModel1, inModel2, inModel3);
    gl_Position = pc.viewProjection * model * vec4(inPosition, 1.0);
    outNormal = mat3(pc.view * model) * inNormal;
    outColor = inColor;
    outOpacity = inInstance.x;
}

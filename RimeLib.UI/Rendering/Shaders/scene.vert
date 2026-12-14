#version 450

// Scene meshes, instanced: each instance brings its model matrix (System.Numerics rows, read as GLSL
// columns, i.e. transposed, like the matrices in mesh.vert) and its opacity. Normals and positions go to
// the fragment shader in world space, where the light and normal maps are worked out.
layout(push_constant) uniform PushConstants
{
    mat4 viewProjection;
    vec4 cameraForward; // xyz: the direction the camera looks
    uvec4 flags;        // x: render mode, y: material flags (see scene.frag)
} pc;

layout(location = 0) in vec3 inPosition;
layout(location = 1) in vec3 inNormal;
layout(location = 2) in vec3 inColor;
layout(location = 3) in vec4 inModel0;
layout(location = 4) in vec4 inModel1;
layout(location = 5) in vec4 inModel2;
layout(location = 6) in vec4 inModel3;
layout(location = 7) in vec4 inInstance; // x: opacity
layout(location = 8) in vec2 inTexCoord;

layout(location = 0) out vec3 outNormal;
layout(location = 1) out vec3 outColor;
layout(location = 2) out float outOpacity;
layout(location = 3) out vec2 outTexCoord;
layout(location = 4) out vec3 outWorldPosition;

void main()
{
    mat4 model = mat4(inModel0, inModel1, inModel2, inModel3);
    vec4 world = model * vec4(inPosition, 1.0);
    gl_Position = pc.viewProjection * world;
    outNormal = mat3(model) * inNormal;
    outColor = inColor;
    outOpacity = inInstance.x;
    outTexCoord = inTexCoord;
    outWorldPosition = world.xyz;
}

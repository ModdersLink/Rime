// The scene of GpuScene.cs. Buffers are reached by address, so a shader needs no bindings.
#extension GL_EXT_buffer_reference_uvec2 : require
#extension GL_EXT_scalar_block_layout : require

layout(buffer_reference, scalar) readonly buffer Vectors { vec3 at[]; };
layout(buffer_reference, scalar) buffer Integers { uint at[]; };
layout(buffer_reference, scalar) readonly buffer Pairs { uvec2 at[]; };

// WallState of ILightBaker.cs
struct State
{
    uint point;
    uvec2 walls;
};

layout(buffer_reference, scalar) readonly buffer States { State at[]; };
layout(buffer_reference, scalar) buffer Floats { float at[]; };

// Lamp of Scene.cs
struct Lamp
{
    vec3 colour;
    vec3 position;
    vec3 forward;
    float radius;
    float innerAngle;
    float outerAngle;
};

layout(buffer_reference, scalar) readonly buffer Lamps { Lamp at[]; };

// CardMaterial of GpuBaker.cs
struct Material
{
    vec3 albedo;
    float openShare;
    uint isDoubleSided;
    uint castsShadow;
};

layout(buffer_reference, scalar) readonly buffer Materials { Material at[]; };

// Data of GpuBaker.cs
layout(buffer_reference, scalar) readonly buffer Data
{
    uvec2 tree;
    Vectors vertices;
    Integers indices;
    Integers triangleMaterials;
    Materials materials;
    Lamps lamps;
    Vectors suns;
    Vectors skyDirections;
    Vectors points;
    Integers paths;   // what each path of a batch found, see probe.glsl
    Floats results;
    Integers met;     // for each state a bit for each path that meets a placement of its walls
    Integers walls;   // for each placement where its walls start in this buffer, twice, and 1 if it is hidden while they stand
    States states;
    Integers firstStates; // of each point
    Pairs changed;    // a state and the number of a path that meets its walls
    Integers firstChanged; // of each state
    Integers standing; // the paths of the batch while all walls stand
    vec4 scale;       // of the direction of a path and of the constant in the light of a point
    float surfaceOffset;
    float lampThreshold;
    uint lampCount;
    uint sunCount;
    uint rays;
    uint bounces;
    uint isSurface;   // points are pairs of a point and its normal
    uint metSize;     // the integers in met for each state
};

// Constants of Gpu.cs
layout(push_constant, scalar) uniform Constants
{
    Data data;
    uint start;       // the first probe of the batch
    uint count;       // items of all submits
    uint first;       // the first item of this submit
};

struct Hit
{
    vec3 position;
    vec3 normal;
    float distance;
    uint material;
    uint placement;
    bool isBackFace;  // a side that the game does not draw
};

// pcg, https://www.pcg-random.org
uint Hash(uint value)
{
    uint state = value * 747796405u + 2891336453u;
    uint word = ((state >> ((state >> 28u) + 4u)) ^ state) * 277803737u;
    return (word >> 22u) ^ word;
}

// From 0 to 1
float ToNumber(uint hash)
{
    return float(hash >> 8) / 16777216.0;
}

// The start of the random numbers for a place, see LightPath.cs
uint Seed(vec3 place)
{
    uvec3 bits = floatBitsToUint(place);
    return Hash(Hash(Hash(bits.x) ^ bits.y) ^ bits.z);
}

uint g_Random;

float Random()
{
    g_Random = Hash(g_Random);
    return ToNumber(g_Random);
}

// HoleNumber of LightPath.cs, for the rays after the last random number
float HoleNumber(uint triangle, uint placement)
{
    return ToNumber(Hash(Hash(g_Random ^ triangle) ^ placement));
}

// A mode of GpuBaker.cs. Each one is a pipeline of its own, so a bake without walls does not pay for them.
layout(constant_id = 0) const uint c_Mode = 0;
const uint c_Notes = 1;
const uint c_Changes = 2;

uvec2 g_Gone = uvec2(0xffffffff);
uint g_Point;
uint g_Path;

// If a placement is not there while the walls of g_Gone are gone.
bool IsHidden(uint placement)
{
    uint start = data.walls.at[placement];
    uint end = data.walls.at[placement + 1] >> 1;
    bool isHidden = (start & 1) != 0;

    for (uint i = start >> 1; i < end; ++i)
    {
        if (any(equal(g_Gone, uvec2(data.walls.at[i]))))
            return !isHidden;
    }

    return isHidden;
}

// Notes the path for each state that changes the placement.
void Note(uint placement)
{
    uint end = data.walls.at[placement + 1] >> 1;
    for (uint i = data.walls.at[placement] >> 1; i < end; ++i)
    {
        uvec2 wall = uvec2(data.walls.at[i]);
        for (uint state = data.firstStates.at[g_Point]; state < data.firstStates.at[g_Point + 1]; ++state)
        {
            uint at = (state - data.firstStates.at[start]) * data.metSize + g_Path / 32;
            uint bit = 1u << g_Path % 32;
            if (any(equal(data.states.at[state].walls, wall)) && (data.met.at[at] & bit) == 0)
                atomicOr(data.met.at[at], bit);
        }
    }
}

// If a ray ends at a triangle that it meets.
// The shadow map of the sun has only what looks to the sun, so a ray to the sun ends only at backs.
bool Stops(uint placement, uint triangle, bool isFront, bool isToSun)
{
    if (c_Mode == c_Notes)
        Note(placement);
    if (c_Mode != 0 && IsHidden(placement))
        return false;

    Material material = data.materials.at[data.triangleMaterials.at[triangle]];
    bool isNotDrawn = isToSun && (material.castsShadow == 0 || (isFront && material.isDoubleSided == 0));
    return !isNotDrawn && HoleNumber(triangle, placement) >= material.openShare;
}

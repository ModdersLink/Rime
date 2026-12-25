// The scene of GpuScene.cs. Buffers are reached by address, so a shader needs no bindings.
#extension GL_EXT_ray_query : require
#extension GL_EXT_buffer_reference_uvec2 : require
#extension GL_EXT_scalar_block_layout : require

layout(buffer_reference, scalar) readonly buffer Vectors { vec3 at[]; };
layout(buffer_reference, scalar) buffer Integers { uint at[]; };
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
    Integers met;     // a bit for each placement that the paths of a probe meet
    vec4 scale;       // of the direction of a path and of the constant in the light of a point
    float surfaceOffset;
    float lampThreshold;
    uint lampCount;
    uint sunCount;
    uint rays;
    uint bounces;
    uint isSurface;   // points are pairs of a point and its normal
    uint metSize;     // the integers in met for each probe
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

// HoleNumber of LightPath.cs, for the ray of the last random number
float HoleNumber(uint triangle, uint placement)
{
    return ToNumber(Hash(Hash(g_Random ^ triangle) ^ placement));
}

// The placements that GpuScene.cs shows and hides.
const uint c_Shown = 1;
const uint c_Hidden = 2;

rayQueryEXT g_Query;

#ifdef NOTES_PLACEMENTS
rayQueryEXT g_HiddenQuery;
uint g_ProbeInBatch;

void Note(uint placement)
{
    uint at = g_ProbeInBatch * data.metSize + placement / 32;
    uint bit = 1u << placement % 32;
    if ((data.met.at[at] & bit) == 0)
        atomicOr(data.met.at[at], bit);
}

void NoteHidden(vec3 origin, vec3 direction, float distance)
{
    rayQueryInitializeEXT(g_HiddenQuery, accelerationStructureEXT(data.tree), gl_RayFlagsNoOpaqueEXT, c_Hidden, origin, 0.0, direction, distance);
    while (rayQueryProceedEXT(g_HiddenQuery))
        Note(rayQueryGetIntersectionInstanceIdEXT(g_HiddenQuery, false));
}
#endif

// The shadow map of the sun has only what looks to the sun, so a ray to the sun ends only at backs.
bool Follow(vec3 origin, vec3 direction, float distance, uint flags, bool isToSun)
{
    g_Random = Hash(g_Random);
    rayQueryInitializeEXT(g_Query, accelerationStructureEXT(data.tree), flags, c_Shown, origin, 0.0, direction, distance);

    while (rayQueryProceedEXT(g_Query))
    {
        uint triangle = rayQueryGetIntersectionInstanceCustomIndexEXT(g_Query, false) + rayQueryGetIntersectionPrimitiveIndexEXT(g_Query, false);
        Material material = data.materials.at[data.triangleMaterials.at[triangle]];
        bool isFront = rayQueryGetIntersectionFrontFaceEXT(g_Query, false);
        bool isNotDrawn = isToSun && (material.castsShadow == 0 || (isFront && material.isDoubleSided == 0));

        if (!isNotDrawn && HoleNumber(triangle, rayQueryGetIntersectionInstanceIdEXT(g_Query, false)) >= material.openShare)
            rayQueryConfirmIntersectionEXT(g_Query);

#ifdef NOTES_PLACEMENTS
        Note(rayQueryGetIntersectionInstanceIdEXT(g_Query, false));
#endif
    }

    bool isHit = rayQueryGetIntersectionTypeEXT(g_Query, true) != gl_RayQueryCommittedIntersectionNoneEXT;

#ifdef NOTES_PLACEMENTS
    if (isHit)
        Note(rayQueryGetIntersectionInstanceIdEXT(g_Query, true));
    NoteHidden(origin, direction, isHit ? rayQueryGetIntersectionTEXT(g_Query, true) : distance);
#endif

    return isHit;
}

bool Trace(vec3 origin, vec3 direction, out Hit hit)
{
    if (!Follow(origin, direction, 1e9, gl_RayFlagsNoneEXT, false))
        return false;

    uint triangle = rayQueryGetIntersectionInstanceCustomIndexEXT(g_Query, true) + rayQueryGetIntersectionPrimitiveIndexEXT(g_Query, true);
    vec3 a = data.vertices.at[data.indices.at[triangle * 3]];
    vec3 b = data.vertices.at[data.indices.at[triangle * 3 + 1]];
    vec3 c = data.vertices.at[data.indices.at[triangle * 3 + 2]];

    // A normal turns with the inverse transposed matrix.
    vec3 normal = normalize(cross(b - a, c - a) * mat3(rayQueryGetIntersectionWorldToObjectEXT(g_Query, true)));
    bool isBack = dot(normal, direction) > 0.0;

    hit.distance = rayQueryGetIntersectionTEXT(g_Query, true);
    hit.position = origin + direction * hit.distance;
    hit.normal = isBack ? -normal : normal;
    hit.material = data.triangleMaterials.at[triangle];
    hit.isBackFace = isBack && data.materials.at[hit.material].isDoubleSided == 0;
    hit.placement = rayQueryGetIntersectionInstanceIdEXT(g_Query, true);
    return true;
}

bool IsBlocked(vec3 origin, vec3 direction, float distance)
{
    return Follow(origin, direction, distance, gl_RayFlagsTerminateOnFirstHitEXT, false);
}

bool IsInShadow(vec3 origin, vec3 toSun)
{
    return Follow(origin, toSun, 1e9, gl_RayFlagsTerminateOnFirstHitEXT | gl_RayFlagsCullFrontFacingTrianglesEXT, true);
}

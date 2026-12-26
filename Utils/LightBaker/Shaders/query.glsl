// Rays on a card with ray tracing.
#extension GL_EXT_ray_query : require

layout(buffer_reference, scalar) readonly buffer Tree
{
    uvec2 placements;
    Vectors vertices;
    Integers indices;   // three for each triangle of all meshes
};

rayQueryEXT g_Query;

bool Follow(vec3 origin, vec3 direction, float distance, bool isAnyEnough, bool isToSun, out Found found)
{
    Tree tree = Tree(data.tree);
    uint flags = (isAnyEnough ? gl_RayFlagsTerminateOnFirstHitEXT : 0) | (isToSun ? gl_RayFlagsCullFrontFacingTrianglesEXT : 0);
    rayQueryInitializeEXT(g_Query, accelerationStructureEXT(tree.placements), flags, 0xff, origin, 0.0, direction, distance);

    while (rayQueryProceedEXT(g_Query))
    {
        uint triangle = rayQueryGetIntersectionInstanceCustomIndexEXT(g_Query, false) + rayQueryGetIntersectionPrimitiveIndexEXT(g_Query, false);
        if (Stops(rayQueryGetIntersectionInstanceIdEXT(g_Query, false), triangle, rayQueryGetIntersectionFrontFaceEXT(g_Query, false), isToSun))
            rayQueryConfirmIntersectionEXT(g_Query);
    }

    if (rayQueryGetIntersectionTypeEXT(g_Query, true) == gl_RayQueryCommittedIntersectionNoneEXT)
        return false;

    if (isAnyEnough)
        return true;

    found.distance = rayQueryGetIntersectionTEXT(g_Query, true);
    found.triangle = rayQueryGetIntersectionInstanceCustomIndexEXT(g_Query, true) + rayQueryGetIntersectionPrimitiveIndexEXT(g_Query, true);
    found.placement = rayQueryGetIntersectionInstanceIdEXT(g_Query, true);

    vec3 a = tree.vertices.at[tree.indices.at[found.triangle * 3]];
    vec3 b = tree.vertices.at[tree.indices.at[found.triangle * 3 + 1]];
    vec3 c = tree.vertices.at[tree.indices.at[found.triangle * 3 + 2]];

    // A normal turns with the inverse transposed matrix.
    found.normal = cross(b - a, c - a) * mat3(rayQueryGetIntersectionWorldToObjectEXT(g_Query, true));
    return true;
}

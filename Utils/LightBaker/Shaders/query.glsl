// Rays on a card with ray tracing.
#extension GL_EXT_ray_query : require

rayQueryEXT g_Query;

bool Follow(vec3 origin, vec3 direction, float distance, bool isAnyEnough, bool isToSun, out Found found)
{
    uint flags = (isAnyEnough ? gl_RayFlagsTerminateOnFirstHitEXT : 0) | (isToSun ? gl_RayFlagsCullFrontFacingTrianglesEXT : 0);
    rayQueryInitializeEXT(g_Query, accelerationStructureEXT(data.tree), flags, 0xff, origin, 0.0, direction, distance);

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

    vec3 a = data.vertices.at[data.indices.at[found.triangle * 3]];
    vec3 b = data.vertices.at[data.indices.at[found.triangle * 3 + 1]];
    vec3 c = data.vertices.at[data.indices.at[found.triangle * 3 + 2]];

    // A normal turns with the inverse transposed matrix.
    found.normal = cross(b - a, c - a) * mat3(rayQueryGetIntersectionWorldToObjectEXT(g_Query, true));
    return true;
}

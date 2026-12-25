// Follows rays by the ray queries of the card.
#extension GL_EXT_ray_query : require

rayQueryEXT g_Query;

bool Follow(vec3 origin, vec3 direction, float distance, uint flags, bool isToSun)
{
    rayQueryInitializeEXT(g_Query, accelerationStructureEXT(data.tree), flags, 0xff, origin, 0.0, direction, distance);

    while (rayQueryProceedEXT(g_Query))
    {
        uint triangle = rayQueryGetIntersectionInstanceCustomIndexEXT(g_Query, false) + rayQueryGetIntersectionPrimitiveIndexEXT(g_Query, false);
        if (Stops(rayQueryGetIntersectionInstanceIdEXT(g_Query, false), triangle, rayQueryGetIntersectionFrontFaceEXT(g_Query, false), isToSun))
            rayQueryConfirmIntersectionEXT(g_Query);
    }

    return rayQueryGetIntersectionTypeEXT(g_Query, true) != gl_RayQueryCommittedIntersectionNoneEXT;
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

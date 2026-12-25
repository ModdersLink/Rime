// Follows rays through the scene, with the ray queries of the card or without them.
struct Found
{
    float distance;
    uint triangle;
    uint placement;
    vec3 normal;      // of the front, of any length
};

#ifdef WALKS_TREE
#include "walk.glsl"
#else
#include "query.glsl"
#endif

bool Trace(vec3 origin, vec3 direction, out Hit hit)
{
    Found found;
    if (!Follow(origin, direction, 1e9, false, false, found))
        return false;

    vec3 normal = normalize(found.normal);
    bool isBack = dot(normal, direction) > 0.0;

    hit.distance = found.distance;
    hit.position = origin + direction * hit.distance;
    hit.normal = isBack ? -normal : normal;
    hit.material = data.triangleMaterials.at[found.triangle];
    hit.isBackFace = isBack && data.materials.at[hit.material].isDoubleSided == 0;
    hit.placement = found.placement;
    return true;
}

bool IsBlocked(vec3 origin, vec3 direction, float distance)
{
    Found found;
    return Follow(origin, direction, distance, true, false, found);
}

bool IsInShadow(vec3 origin, vec3 toSun)
{
    Found found;
    return Follow(origin, toSun, 1e9, true, true, found);
}

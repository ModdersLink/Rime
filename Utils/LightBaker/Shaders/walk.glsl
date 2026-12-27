// Rays on a card without ray tracing: walks through the trees of GpuTreeScene.cs.
const uint c_Leaf = 1u << 31;       // three bits for the number of triangles less one, then the first triangle or the placement
const uint c_Number = 0xfffffff;    // the bits for the triangle, the placement or the node
const uint c_None = 0xffffffff;

struct Node
{
    mat3x4 low;         // x, y and z of all four children
    mat3x4 high;
    uvec4 children;
};

struct Triangle
{
    vec3 a, b, c;
    uint number;
};

struct Placement
{
    mat3x4 toObject;    // the rows of the matrix
    uint root;
    uint needsCheck;    // see ScenePlacements.cs
    uint number;
};

layout(buffer_reference, scalar) readonly buffer Nodes { Node at[]; };
layout(buffer_reference, scalar) readonly buffer Triangles { Triangle at[]; };
layout(buffer_reference, scalar) readonly buffer Placements { Placement at[]; };
layout(buffer_reference, scalar) readonly buffer Tree
{
    Nodes nodes;
    Triangles triangles;    // in the order of the leaves
    Placements placements;  // too
    uint root;
};

// The nodes with children that are still to do, and in the upper four bits which. A larger stack is slower, so it has only the levels of the trees.
layout(constant_id = 1) const uint c_StackSize = 32;
uint g_Stack[c_StackSize];

vec3 Invert(vec3 direction)
{
    return 1.0 / mix(direction, vec3(1e-20), lessThan(abs(direction), vec3(1e-20)));
}

// The test of Embree with Pluecker coordinates. Two triangles with a common edge leave no gap.
bool MeetsTriangle(Triangle triangle, vec3 origin, vec3 direction, float most, out float distance, out bool isFront)
{
    vec3 a = triangle.a - origin;
    vec3 b = triangle.b - origin;
    vec3 c = triangle.c - origin;

    float u = dot(cross(c - a, c + a), direction);
    float v = dot(cross(a - b, a + b), direction);
    float w = dot(cross(b - c, b + c), direction);
    if (min(u, min(v, w)) < 0.0 && max(u, max(v, w)) > 0.0)
        return false;

    vec3 normal = cross(b - a, c - a);
    float slope = dot(normal, direction);
    distance = dot(normal, a) / slope;
    isFront = slope < 0.0;
    return slope != 0.0 && distance > 0.0 && distance < most;
}

bool Follow(vec3 worldOrigin, vec3 worldDirection, float distance, bool isAnyEnough, bool isToSun, out Found found)
{
    Tree tree = Tree(data.tree);
    vec3 origin = worldOrigin;
    vec3 direction = worldDirection;
    vec3 inverse = Invert(direction);
    uint placement = c_None;    // where the ray is now, or none in the tree over the placements
    uint placementNumber;
    bool needsCheck;
    uint node = tree.root;
    uint children = 15;         // a bit for each child of the node that is still to do
    int size = 0;
    int sizeOutside = 0;        // of the stack without the nodes of the placement

    uint best = c_None;
    uint bestPlacement;
    found.distance = distance;

    while (true)
    {
        if ((node & c_Leaf) == 0)
        {
            Node box = tree.nodes.at[node];
            vec4 aX = (box.low[0] - origin.x) * inverse.x, bX = (box.high[0] - origin.x) * inverse.x;
            vec4 aY = (box.low[1] - origin.y) * inverse.y, bY = (box.high[1] - origin.y) * inverse.y;
            vec4 aZ = (box.low[2] - origin.z) * inverse.z, bZ = (box.high[2] - origin.z) * inverse.z;
            vec4 enter = max(max(min(aX, bX), min(aY, bY)), max(min(aZ, bZ), vec4(0.0)));
            // A little more, for the rounding
            vec4 leave = min(min(max(aX, bX), max(aY, bY)), min(max(aZ, bZ), vec4(found.distance))) * 1.0000004;

            uint met = 0;
            uint nearest;
            float least = 1e30;
            for (uint i = 0; i < 4; ++i)
            {
                if ((children >> i & 1) == 0 || enter[i] > leave[i])
                    continue;

                met |= 1u << i;
                if (enter[i] < least)
                {
                    nearest = i;
                    least = enter[i];
                }
            }

            if (met != 0)
            {
                met &= ~(1u << nearest);
                if (met != 0)
                    g_Stack[size++] = met << 28 | node;

                node = box.children[nearest];
                children = 15;
                continue;
            }
        }
        else if (placement == c_None)
        {
            placement = node & c_Number;
            Placement entered = tree.placements.at[placement];
            placementNumber = entered.number;
            needsCheck = entered.needsCheck != 0;
            sizeOutside = size;
            node = entered.root;
            origin = vec4(worldOrigin, 1.0) * entered.toObject;
            direction = vec4(worldDirection, 0.0) * entered.toObject;
            inverse = Invert(direction);
            continue;
        }
        else
        {
            uint start = node & c_Number;
            uint end = start + (node >> 28 & 7) + 1;
            for (uint i = start; i < end; ++i)
            {
                Triangle triangle = tree.triangles.at[i];
                float at;
                bool isFront;
                if (!MeetsTriangle(triangle, origin, direction, found.distance, at, isFront))
                    continue;

                if (needsCheck ? !Stops(placementNumber, triangle.number, isFront, isToSun) : isToSun && isFront)
                    continue;

                if (isAnyEnough)
                    return true;

                best = i;
                bestPlacement = placement;
                found.distance = at;
            }
        }

        if (size == 0)
            break;

        if (placement != c_None && size == sizeOutside)
        {
            placement = c_None;
            origin = worldOrigin;
            direction = worldDirection;
            inverse = Invert(direction);
        }

        uint waiting = g_Stack[--size];
        node = waiting & c_Number;
        children = waiting >> 28;
    }

    if (best == c_None)
        return false;

    Triangle triangle = tree.triangles.at[best];
    Placement met = tree.placements.at[bestPlacement];
    found.triangle = triangle.number;
    found.placement = met.number;

    // A normal turns with the inverse transposed matrix.
    found.normal = (met.toObject * cross(triangle.b - triangle.a, triangle.c - triangle.a)).xyz;
    return true;
}

// What paths.comp and collect.comp share.
#include "scene.glsl"

// A path: the direction where it left to the sky and flags, then the light of that direction, of each sun step and of the lamps.
const uint c_NoSky = 0xFF;
const uint c_SkyMask = 0xFF;
const uint c_SeesSky = 0x100;
const uint c_BackFace = 0x200;

uint PathSize() { return data.sunCount + 3; }

const uint c_SkyDirections = 24;
const float c_Pi = 3.14159265;

vec3 SphereDirection(float height, float turn)
{
    float y = 1.0 - 2.0 * height;
    float radius = sqrt(max(0.0, 1.0 - y * y));
    float angle = fract(turn) * 2.0 * c_Pi;
    return vec3(radius * cos(angle), y, radius * sin(angle));
}

// The first direction of a path of a probe.
vec3 ProbeDirection(uint probe, uint ray)
{
    uint seed = Seed(data.points.at[probe]);
    vec2 turn = vec2(ToNumber(Hash(seed + 1)), ToNumber(Hash(seed + 2)));
    return SphereDirection((float(ray) + turn.y) / float(data.rays), fract(float(ray) * 0.61803399) + turn.x);
}

// Three numbers of 9 bits with one exponent, as in VK_FORMAT_E5B9G9R9_UFLOAT_PACK32.
uint PackLight(vec3 light)
{
    light = clamp(light, 0.0, 65408.0);
    float top = max(max(light.x, light.y), light.z);
    int exponent = max(-16, top > 0.0 ? int(floor(log2(top))) : -16) + 16;
    float scale = exp2(float(exponent - 24));

    if (uint(floor(top / scale + 0.5)) == 512)
    {
        ++exponent;
        scale *= 2.0;
    }

    uvec3 mantissa = uvec3(floor(light / scale + 0.5));
    return uint(exponent) << 27 | mantissa.z << 18 | mantissa.y << 9 | mantissa.x;
}

vec3 UnpackLight(uint value)
{
    return vec3(value & 511u, value >> 9 & 511u, value >> 18 & 511u) * exp2(float(int(value >> 27) - 24));
}

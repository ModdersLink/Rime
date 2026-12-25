#!/usr/bin/env sh
# Rebuilds the embedded SPIR-V from the GLSL sources. Needs glslang (Vulkan SDK).
set -e
cd "$(dirname "$0")"
for shader in *.comp; do
    glslang --target-env vulkan1.2 -o "${shader%.comp}.spv" "$shader"
done
# The same paths, which also note what they meet
glslang --target-env vulkan1.2 -DNOTES_PLACEMENTS -o met.spv paths.comp

#!/usr/bin/env sh
# Rebuilds the embedded SPIR-V from the GLSL sources. Needs glslang (Vulkan SDK).
set -e
cd "$(dirname "$0")"
for shader in *.comp; do
    glslang --target-env vulkan1.2 -o "${shader%.comp}.spv" "$shader"
done

# For cards without ray tracing
for name in trace paths; do
    glslang --target-env vulkan1.2 -DWALKS_TREE -o "$name-walk.spv" "$name.comp"
done

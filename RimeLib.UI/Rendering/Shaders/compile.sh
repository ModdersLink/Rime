#!/usr/bin/env sh
# Rebuilds the embedded SPIR-V from the GLSL sources. Needs glslc (Vulkan SDK or shaderc).
set -e
cd "$(dirname "$0")"
for shader in *.vert *.frag; do
    glslc "$shader" -o "$shader.spv"
done

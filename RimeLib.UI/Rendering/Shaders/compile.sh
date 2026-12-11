#!/usr/bin/env sh
# Rebuilds the embedded SPIR-V from the GLSL sources. Needs glslc (Vulkan SDK or shaderc).
set -e
cd "$(dirname "$0")"
glslc mesh.vert -o mesh.vert.spv
glslc mesh.frag -o mesh.frag.spv

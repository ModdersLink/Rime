#version 450

// Marks the pixels of selected objects; the outline pass draws around them.
layout(location = 0) out float outMask;

void main()
{
    outMask = 1.0;
}

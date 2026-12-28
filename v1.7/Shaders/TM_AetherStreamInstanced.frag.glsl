#version 450

layout(std430, set = 2, binding = 3) readonly buffer _StreamSegs {
    vec4 streamSegs[];
};

#include "TM_AetherStreamBody.glsl"

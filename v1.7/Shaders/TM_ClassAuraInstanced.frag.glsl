#version 450

layout(std430, set = 2, binding = 3) readonly buffer _AuraData {
    vec4 auraData[];
};

#include "TM_ClassAuraBody.glsl"

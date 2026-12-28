#version 450

layout(location = 0) in vec3 inPosition; // @vertex Position required
layout(location = 2) in vec4 inColor;    // @vertex Color optional @default = vec4(1.0, 1.0, 1.0, 1.0)
layout(location = 3) in vec4 inUv0;      // @vertex TexCoord0 optional @default = vec4(0.0, 0.0, 0.0, 0.0)

layout(set = 0, binding = 0) uniform VertexUniforms {
    mat4 ViewProj;
} uVertex;

layout(set = 2, binding = 0) uniform MaterialUniforms {
    vec4 _StreamParams; // x=time, y=tier, z=opacity, w=altitudeY
} u;

// 3 vec4s (48 bytes) per segment instance:
//   [base + 0] = (p0.x, p0.z, p1.x, p1.z)
//   [base + 1] = (n0.x, n0.z, n1.x, n1.z)
//   [base + 2] = (u0, band, phase01, fade)
layout(std430, set = 2, binding = 3) readonly buffer _StreamSegs {
    vec4 streamSegs[];
};

layout(location = 0) out vec2 vGround;
layout(location = 1) out vec4 vColor;
layout(location = 2) out vec2 vUv;

void main() {
    int base = gl_InstanceIndex * 3;
    vec4 ep = streamSegs[base];
    vec4 nr = streamSegs[base + 1];
    vec4 meta = streamSegs[base + 2];

    float along = inUv0.x;
    float side = inUv0.y * 2.0 - 1.0;

    vec2 p0 = ep.xy;
    vec2 p1 = ep.zw;
    vec2 n0 = nr.xy;
    vec2 n1 = nr.zw;
    vec2 p = mix(p0, p1, along) + mix(n0, n1, along) * side;

    float y = u._StreamParams.w;
    vec4 world = vec4(p.x, y, p.y, 1.0);

    float uCoord = meta.x + along * (1.0 / 6.0);
    float band = meta.y;
    float v0 = (band + 0.15) * 0.1;
    float v1 = (band + 0.85) * 0.1;

    vGround = world.xz;
    vColor = vec4(1.0, inUv0.y, meta.z, meta.w);
    vUv = vec2(uCoord, mix(v0, v1, inUv0.y));
    gl_Position = uVertex.ViewProj * world;
}

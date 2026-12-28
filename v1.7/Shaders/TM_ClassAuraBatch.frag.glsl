#version 450

layout(location = 0) in vec2 vGround;
layout(location = 1) in vec4 vColor;
layout(location = 2) in vec2 vUv;
layout(location = 0) out vec4 outColor;

layout(set = 2, binding = 0) uniform MaterialUniforms {
    vec4 _AuraParams; // x=time, y=tier (1=Enhanced, 2=Ultra), z=opacity, w=0
} u;

float bell(float x, float w) {
    float q = x / max(w, 0.0005);
    return exp(-q * q);
}

void main() {
    float time = u._AuraParams.x;
    float tier = u._AuraParams.y;
    float opacity = u._AuraParams.z;

    vec2 p = vUv * 2.0 - 1.0;
    float r = length(p);
    if (r > 1.0) discard;

    // vColor.a encodes per-pawn phase seed (0..1)
    float phase = time * 2.1 + vColor.a * 6.28318;
    float pulse = 0.5 + 0.5 * sin(phase);
    float ringR = 0.72 + 0.04 * pulse;
    float ring = bell(r - ringR, 0.085);
    float haze = pow(clamp(1.0 - r, 0.0, 1.0), 2.1) * 0.34;
    float detail = tier > 1.5 ? (0.88 + 0.14 * sin(atan(p.y, p.x) * 6.0 - time * 1.6 + vColor.a * 12.0)) : 1.0;

    float strength = (ring * 0.92 * detail + haze) * (0.78 + 0.22 * pulse) * opacity;
    vec3 col = vColor.rgb;
    vec3 hot = mix(col, vec3(1.0), 0.38);
    vec3 light = col * strength * 1.25 + hot * (bell(r - ringR, 0.032) * 0.48 * detail * opacity);
    vec3 mapped = 1.0 - exp(-light);
    float alpha = clamp(max(max(mapped.r, max(mapped.g, mapped.b)), strength), 0.0, 1.0);
    if (alpha <= 0.004) discard;
    outColor = vec4(clamp(mapped / max(alpha, 0.001), 0.0, 1.0), alpha);
}

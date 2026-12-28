#version 450

layout(location = 0) in vec2 vGround;
layout(location = 1) in vec4 vColor;
layout(location = 2) in vec2 vUv;
layout(location = 0) out vec4 outColor;

layout(set = 2, binding = 0) uniform MaterialUniforms {
    vec4 _ConduitParams; // x=time, y=tier (1=Enhanced, 2=Ultra), z=speedScale, w=opacity
} u;

float bell(float x, float w) {
    float q = x / max(w, 0.0005);
    return exp(-q * q);
}

void main() {
    float time = u._ConduitParams.x;
    float tier = u._ConduitParams.y;
    float speed = u._ConduitParams.z;
    float opacity = u._ConduitParams.w;

    // vUv.x runs along conduit segment length; vUv.y runs across conduit width (0..1)
    float ny = vUv.y * 2.0 - 1.0;
    float tubeMask = smoothstep(0.98, 0.52, abs(ny));
    if (tubeMask <= 0.005) discard;

    // vColor.rgb = fluid color (Pure Mana cyan or dominant impurity hue), vColor.a = flow activity (0.15 idle .. 1.0 active)
    float active = clamp(vColor.a, 0.0, 1.0);
    vec3 baseCol = vColor.rgb;
    vec3 hotCol = mix(baseCol, vec3(1.0, 0.99, 1.0), 0.60);

    // Conveyor-like GPU chevrons / pulses running smoothly along the pipe axis with zero CPU animation cost
    float scroll = vUv.x * 1.8 - time * (0.85 + active * 2.4) * speed;
    float chevronCoord = scroll - abs(ny) * 0.55;
    float pulse = pow(max(0.0, 0.5 + 0.5 * sin(chevronCoord * 6.28318)), 3.2);
    float secondary = tier > 1.5 ? (0.5 + 0.5 * sin((vUv.x * 4.0 - time * (2.2 + active * 3.2) * speed) * 6.28318)) : 0.0;

    float core = bell(ny, 0.24);
    float glow = tubeMask * (0.24 + 0.76 * active);
    float pulseVis = pulse * (0.38 + 0.62 * active);
    vec3 light = baseCol * (glow * 0.45 + pulseVis * 1.35 * tubeMask)
               + hotCol * (core * (0.14 + pulseVis * 1.65 + secondary * active * 0.30));

    vec3 mapped = 1.0 - exp(-light);
    float alpha = clamp(max(max(mapped.r, max(mapped.g, mapped.b)), glow * 0.45) * opacity, 0.0, 1.0);
    if (alpha <= 0.005) discard;
    outColor = vec4(clamp(mapped / max(alpha, 0.001), 0.0, 1.0), alpha);
}

#version 450

layout(location = 0) in vec2 vGround;
layout(location = 1) in vec4 vColor;
layout(location = 2) in vec2 vUv;
layout(location = 0) out vec4 outColor;

layout(set = 2, binding = 0) uniform MaterialUniforms {
    vec4 _RiftParams; // x=time, y=styleId (0=ElementalRift, 1=Cooler, 2=MageLight, 3=InfernalRift), z=intensity, w=tier
    vec4 _RiftColor;  // rgb=primary, a=alpha
    vec4 _RiftGlow;   // rgb=secondary/core, a=seed
} u;

const float PI = 3.14159265;

float bell(float x, float w) {
    float q = x / max(w, 0.0005);
    return exp(-q * q);
}

void main() {
    float time = u._RiftParams.x;
    int style = int(u._RiftParams.y + 0.5);
    float intensity = clamp(u._RiftParams.z, 0.0, 2.0);
    float tier = u._RiftParams.w;
    float seed = u._RiftGlow.a;

    vec2 p = vUv * 2.0 - 1.0;
    float r = length(p);
    if (r > 1.0) discard;
    float a = atan(p.y, p.x);

    vec3 c1 = u._RiftColor.rgb;
    vec3 c2 = u._RiftGlow.rgb;
    vec3 light = vec3(0.0);
    float alpha = 0.0;

    if (style == 0) {
        // Elemental Rift: deep obsidian void core + crisp swirling arcane-cyan/violet filaments & radiant rim
        float swirlA = sin(a * 4.0 - r * 14.0 - time * 3.0 + seed) * 0.5 + 0.5;
        float swirlB = cos(a * 6.0 - r * 18.0 - time * 2.2 - seed * 0.7) * 0.5 + 0.5;
        float strands = pow(max(0.0, swirlA), 2.4) * 0.8 + (tier > 1.5 ? pow(max(0.0, swirlB), 3.0) * 0.55 : 0.0);
        float holeMask = smoothstep(0.18, 0.36, r);
        float outerMask = smoothstep(0.98, 0.42, r);
        float abyss = smoothstep(0.40, 0.14, r);
        float rim = bell(r - 0.58, 0.085);
        float innerRim = bell(r - 0.32, 0.038);
        light = c1 * (outerMask * holeMask * (0.28 + strands * 1.15) + rim * 1.05)
              + c2 * (innerRim * 1.65 + rim * strands * 0.90) * intensity;
        // Dark abyssal mouth at center (high alpha, near-black color)
        vec3 colOut = light * intensity;
        vec3 mappedRift = 1.0 - exp(-colOut);
        float brightAlpha = clamp((outerMask * holeMask * (0.35 + strands * 0.65) + rim * 0.78 + innerRim * 0.85) * u._RiftColor.a, 0.0, 1.0);
        float aOut = max(brightAlpha, abyss * 0.92 * u._RiftColor.a);
        if (aOut <= 0.005) discard;
        vec3 finalRgb = mix(vec3(0.015, 0.01, 0.045), clamp(mappedRift / max(brightAlpha, 0.001), 0.0, 1.0), holeMask);
        outColor = vec4(finalRgb, aOut);
        return;
    } else if (style == 1) {
        // Arcane Cooler: crisp crystalline frost star + pulsing cold halo
        float rotA = a + time * 0.65 + seed;
        float crystal = pow(max(0.0, abs(cos(rotA * 3.0))), 3.0) * smoothstep(0.88, 0.15, r);
        float ring = bell(r - (0.62 + 0.05 * sin(time * 2.2 + seed)), 0.07);
        float mist = smoothstep(0.95, 0.10, r) * (0.35 + 0.15 * sin(r * 10.0 - time * 2.0));
        light = (c1 * (mist + ring * 1.15) + c2 * (crystal * 1.25 + bell(r, 0.24))) * intensity;
        alpha = clamp((mist * 0.55 + ring * 0.70 + crystal * 0.60) * u._RiftColor.a, 0.0, 1.0);
    } else if (style == 2) {
        // MageLight: soft hovering luminous orb with gentle breathing corona
        float pulse = 0.88 + 0.16 * sin(time * 3.4 + seed);
        float halo = bell(r, 0.52 * pulse);
        float core = bell(r, 0.20 * pulse);
        light = (c1 * halo * 1.2 + c2 * core * 2.1) * intensity;
        alpha = clamp((halo * 0.85 + core) * u._RiftColor.a, 0.0, 1.0);
    } else {
        // Infernal Rift: charred abyssal fissure core + jagged roaring crimson/magma spiral arms
        float warp = sin(a * 5.0 + r * 8.0 - time * 3.6 + seed) * 0.085;
        float rr = r + warp * smoothstep(0.12, 0.82, r);
        float holeMask = smoothstep(0.16, 0.34, rr);
        float abyss = smoothstep(0.38, 0.12, rr);
        float outerMask = smoothstep(0.96, 0.38, rr);
        float spiral = pow(max(0.0, sin(a * 3.0 - rr * 14.0 - time * 3.2) * 0.5 + 0.5), 2.2);
        float rim = bell(rr - 0.52, 0.075);
        float hotEdge = bell(rr - 0.30, 0.032);
        vec3 colOut = (c1 * (outerMask * holeMask * (0.35 + spiral * 1.25) + rim * 1.2)
                    + c2 * (hotEdge * 1.9 + rim * spiral * 1.1)) * intensity;
        vec3 mappedRift = 1.0 - exp(-colOut);
        float brightAlpha = clamp((outerMask * holeMask * (0.40 + spiral * 0.65) + rim * 0.82 + hotEdge * 0.85) * u._RiftColor.a, 0.0, 1.0);
        float aOut = max(brightAlpha, abyss * 0.94 * u._RiftColor.a);
        if (aOut <= 0.005) discard;
        vec3 finalRgb = mix(vec3(0.04, 0.005, 0.008), clamp(mappedRift / max(brightAlpha, 0.001), 0.0, 1.0), holeMask);
        outColor = vec4(finalRgb, aOut);
        return;
    }

    vec3 mapped = 1.0 - exp(-light);
    if (alpha <= 0.005) discard;
    outColor = vec4(clamp(mapped / max(alpha, 0.001), 0.0, 1.0), alpha);
}

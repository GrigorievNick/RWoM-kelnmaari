#version 450

layout(location = 0) in vec2 vGround;
layout(location = 1) in vec4 vColor;
layout(location = 2) in vec2 vUv;
layout(location = 0) out vec4 outColor;

layout(set = 2, binding = 0) uniform MaterialUniforms {
    vec4 _FxParams; // x=time, y=effectId (0..7), z=charge/strength, w=pulse
    vec4 _FxColor;  // rgb=tint, a=alpha
    vec4 _FxSize;   // x=aspectX, y=aspectY, z=dir/mirror, w=tier (1=Enhanced, 2=Ultra)
} u;

const float PI = 3.14159265;
const float TAU = 6.28318530;

float bell(float x, float w) {
    float q = x / max(w, 0.0005);
    return exp(-q * q);
}

float hash11(float p) {
    p = fract(p * 0.1031);
    p *= p + 33.33;
    p *= p + p;
    return fract(p);
}

float ringGlow(vec2 p, float radius, float width) {
    return bell(length(p) - radius, width);
}

void main() {
    float time = u._FxParams.x;
    int fx = int(u._FxParams.y + 0.5);
    float charge = clamp(u._FxParams.z, 0.0, 1.5);
    float pulse = clamp(u._FxParams.w, 0.0, 1.5);
    float tier = u._FxSize.w;
    float mirror = u._FxSize.z;

    vec2 p = vUv * 2.0 - 1.0;
    vec3 col = u._FxColor.rgb;
    vec3 hot = mix(col, vec3(1.0, 0.96, 1.0), 0.55);
    float glow = 0.0;
    float core = 0.0;

    if (fx == 0) {
        // Legacy Capacitor: 5 lit rune nodes vertically spaced along central column
        for (int i = 0; i < 5; i++) {
            float fy = -0.58 + float(i) * 0.29;
            float lit = clamp(charge * 5.0 - float(i), 0.0, 1.0);
            float d = length(p - vec2(0.0, fy));
            float node = bell(d, 0.13) * (lit * 0.72 + pulse * 0.35);
            vec2 dp = abs(p - vec2(0.0, fy));
            float rune = bell(dp.x * 1.3 + dp.y, 0.045) * (lit * 0.65);
            glow += node;
            core += rune;
        }
    } else if (fx == 1) {
        // Legacy Pocket: 3 rotating energy arcs inside fixed ellipse + pulse ring
        vec2 ep = vec2(p.x / 0.70, p.y / 0.78);
        float r = length(ep);
        float ang = atan(ep.y, ep.x);
        float ring = bell(r - 0.92, 0.045) * charge * 0.45;
        float arcs = 0.0;
        for (int i = 0; i < 3; i++) {
            float centerA = time * 0.85 + float(i) * (TAU / 3.0);
            float da = abs(mod(ang - centerA + PI, TAU) - PI);
            arcs += smoothstep(0.68, 0.18, da) * bell(r - 0.92, 0.055) * charge * 0.75;
        }
        float wave = 0.0;
        if (pulse > 0.01) {
            float wr = 0.65 + (1.0 - clamp(pulse, 0.0, 1.0)) * 0.32;
            wave = bell(r - wr, 0.04) * pulse * 0.65;
        }
        glow = ring + arcs + wave;
        core = arcs * 0.65 + wave * 0.5;
    } else if (fx == 2) {
        // Legacy Default Circle: outer ring + 10 orbiting runes + pulse burst
        vec2 ep = vec2(p.x / 0.68, p.y / 0.78);
        float r = length(ep);
        float ang = atan(ep.y, ep.x);
        glow += bell(r - 0.95, 0.035) * charge * 0.58;
        for (int i = 0; i < 10; i++) {
            float ca = time * 0.24 + float(i) * (TAU / 10.0);
            vec2 rp = vec2(cos(ca) * 0.95, sin(ca) * 0.95);
            float d = length(ep - rp);
            float g = bell(d, 0.085) * (charge * 0.72 + pulse * 0.30);
            glow += g;
            core += bell(d, 0.035) * (charge * 0.65 + pulse * 0.25);
        }
        if (pulse > 0.01) {
            float wr = 0.22 + (1.0 - clamp(pulse, 0.0, 1.0)) * 0.76;
            glow += bell(r - wr, 0.055) * pulse * 0.75 + bell(r, 0.45) * pulse * 0.35;
        }
    } else if (fx == 3) {
        // Production Gemcutting: 7 rising shimmering sparks
        for (int i = 0; i < 7; i++) {
            float fi = float(i);
            float q = fract(time * 0.52 + fi / 7.0);
            vec2 sp = vec2(sin(fi * 7.0) * 0.34 * q, -0.35 + q * 0.85);
            float d = length(p - sp);
            float fade = (1.0 - q) * smoothstep(0.0, 0.12, q) * charge;
            glow += bell(d, 0.11) * fade * 0.95;
            core += bell(d, 0.04) * fade * 1.1;
        }
    } else if (fx == 4) {
        // Production Scribing: 3 rising rotating rune glyphs
        for (int i = 0; i < 3; i++) {
            float fi = float(i);
            float q = fract(time * 0.32 + fi / 3.0);
            vec2 sp = vec2(sin(fi * 8.0) * 0.28, -0.30 + q * 0.82);
            vec2 dp = p - sp;
            float ca = cos(q * 1.6);
            float sa = sin(q * 1.6);
            vec2 rp = abs(vec2(dp.x * ca - dp.y * sa, dp.x * sa + dp.y * ca));
            float fade = sin(q * PI) * charge;
            float glyph = bell(rp.x * 1.2 + rp.y * 0.8, 0.075) * fade;
            glow += bell(length(dp), 0.15) * fade * 0.45 + glyph * 0.7;
            core += glyph * 0.9;
        }
    } else if (fx == 5) {
        // Production Forge: symmetric dual curved energy streams + 6 racing embers
        float sgn = (mirror < 0.0) ? -1.0 : 1.0;
        for (int side = -1; side <= 1; side += 2) {
            float fs = float(side) * sgn;
            vec2 fp = vec2(p.x * fs, p.y);
            float ax = clamp((fp.x + 0.02) / 0.82, 0.0, 1.0);
            float arcY = 0.28 * sin(ax * PI) - 0.06;
            float dLine = abs(fp.y - arcY) * step(0.0, fp.x) * step(fp.x, 0.85);
            glow += bell(dLine, 0.045) * charge * 0.55 * smoothstep(0.0, 0.08, fp.x) * (1.0 - smoothstep(0.75, 0.88, fp.x));
            for (int i = 0; i < 3; i++) {
                float q = fract(time * 0.55 + float(i) / 3.0);
                vec2 ep = vec2(q * 0.82, 0.28 * sin(q * PI) - 0.06);
                float d = length(fp - ep);
                glow += bell(d, 0.11) * charge * 0.75;
                core += bell(d, 0.04) * charge * 0.9;
            }
        }
    } else if (fx == 6) {
        // Production SmallMagicCircle: soft ring + 3 orbiting wisps
        glow += ringGlow(p, 0.56, 0.04) * charge * 0.42;
        for (int i = 0; i < 3; i++) {
            float a = time * 0.72 + float(i) * (TAU / 3.0);
            vec2 wp = vec2(cos(a) * 0.56, sin(a) * 0.56);
            float d = length(p - wp);
            glow += bell(d, 0.14) * charge * 0.85;
            core += bell(d, 0.05) * charge * 0.95;
        }
    } else {
        // Production MagicCircle: crisp arcane ring + 12 orbiting runes
        glow += ringGlow(p, 0.78, 0.032) * charge * 0.48;
        if (tier > 1.5) {
            glow += ringGlow(p, 0.62, 0.018) * charge * 0.25;
        }
        for (int i = 0; i < 12; i++) {
            float a = time * 0.22 + float(i) * (TAU / 12.0);
            vec2 wp = vec2(cos(a) * 0.78, sin(a) * 0.78);
            float d = length(p - wp);
            glow += bell(d, 0.075) * charge * 0.75;
            core += bell(d, 0.028) * charge * 0.85;
        }
    }

    if (tier > 1.5) {
        float shimmer = 0.92 + 0.12 * sin(time * 3.8 + atan(p.y, p.x) * 4.0);
        glow *= shimmer;
    }

    vec3 rgb = col * glow * 1.45 + hot * core * 1.35;
    vec3 mapped = 1.0 - exp(-rgb);
    float alpha = clamp(max(max(mapped.r, max(mapped.g, mapped.b)), (glow + core) * 0.55) * u._FxColor.a, 0.0, 1.0);
    if (alpha <= 0.005) discard;
    outColor = vec4(clamp(mapped / max(alpha, 0.001), 0.0, 1.0), alpha);
}

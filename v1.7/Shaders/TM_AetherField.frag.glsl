#version 450

layout(location = 0) in vec2 vGround;
layout(location = 1) in vec4 vColor;
layout(location = 2) in vec2 vUv;
layout(location = 0) out vec4 outColor;

layout(set = 2, binding = 0) uniform MaterialUniforms {
    vec4 _MapParams; // @default = vec4(250.0, 250.0, 0.0, 2.0)
    vec4 _SubParams; // @default = vec4(0.0, 0.48, 0.0, 0.0)
} u;

// _AetherCells: 2 packed RGBA8 uints per cell (zero-copy persistent VRAM SSBO, row-major z*w + x, NO row flip):
//   [base + 0] = R:density/2.55, G:velX*0.5+0.5, B:velZ*0.5+0.5, A:visible
//   [base + 1] = R:slot ((slot+1)*32/255 for 0..7), G:impStr, B:engMask, A:255
layout(set = 2, binding = 1) uniform sampler2D _FlowAtlas;   // @default = black
layout(std430, set = 2, binding = 2) readonly buffer _AetherCells {
    uint aetherCells[];
};

float bell(float x, float w) { float q = x / max(w, 0.001); return exp(-q * q); }

vec3 evalDensityColor(float density, float cb) {
    if (cb > 0.5) {
        // Cividis-inspired monotonic luminance ramp (zero red-green ambiguity)
        vec3 b0 = vec3(0.04, 0.06, 0.20); // 0% Vacuum
        vec3 b1 = vec3(0.10, 0.26, 0.58); // 48% Leeward
        vec3 b2 = vec3(0.24, 0.50, 0.78); // 82% Trough
        vec3 b3 = vec3(0.56, 0.74, 0.88); // 102% Baseline
        vec3 b4 = vec3(0.90, 0.84, 0.50); // 132% Leyline crest
        vec3 b5 = vec3(1.00, 0.97, 0.72); // 205%+ Surge sanctum

        if (density <= 0.48) return mix(b0, b1, clamp(density / 0.48, 0.0, 1.0));
        if (density <= 0.82) return mix(b1, b2, clamp((density - 0.48) / 0.34, 0.0, 1.0));
        if (density <= 1.02) return mix(b2, b3, clamp((density - 0.82) / 0.20, 0.0, 1.0));
        if (density <= 1.32) return mix(b3, b4, clamp((density - 1.02) / 0.30, 0.0, 1.0));
        return mix(b4, b5, clamp((density - 1.32) / 0.78, 0.0, 1.0));
    }

    vec3 c0 = vec3(0.05, 0.07, 0.22); // 0% Vacuum
    vec3 c1 = vec3(0.10, 0.27, 0.70); // 48% Leeward shadow
    vec3 c2 = vec3(0.11, 0.56, 0.86); // 82% Calm trough
    vec3 c3 = vec3(0.16, 0.86, 0.72); // 102% Baseline pure mana
    vec3 c4 = vec3(0.68, 0.36, 0.98); // 132% Leyline crest
    vec3 c5 = vec3(1.00, 0.78, 0.26); // 205%+ Surge sanctum

    if (density <= 0.48) return mix(c0, c1, clamp(density / 0.48, 0.0, 1.0));
    if (density <= 0.82) return mix(c1, c2, clamp((density - 0.48) / 0.34, 0.0, 1.0));
    if (density <= 1.02) return mix(c2, c3, clamp((density - 0.82) / 0.20, 0.0, 1.0));
    if (density <= 1.32) return mix(c3, c4, clamp((density - 1.02) / 0.30, 0.0, 1.0));
    return mix(c4, c5, clamp((density - 1.32) / 0.78, 0.0, 1.0));
}

vec3 evalImpurityHue(float slotNorm, float cb) {
    // 8 buckets: slot = floor(slotNorm * 255.0 / 32.0 + 0.5) - 1  (0..3 core, 4..7 elemental)
    int s = int(floor(slotNorm * 255.0 / 32.0 + 0.5)) - 1;
    if (s < 0) return cb > 0.5 ? vec3(0.56, 0.74, 0.88) : vec3(0.16, 0.86, 0.72);
    if (cb > 0.5) {
        if (s == 0) return vec3(0.92, 0.42, 0.02); // Necrotic (Okabe-Ito Vermilion-Orange)
        if (s == 1) return vec3(0.72, 0.44, 0.98); // Wild Surge (Periwinkle-Violet)
        if (s == 2) return vec3(0.52, 0.92, 1.00); // Anima Grace (Ice-White Sky)
        if (s == 3) return vec3(0.18, 0.14, 0.32); // Void Haze (Obsidian-Slate)
        if (s == 4) return vec3(0.96, 0.50, 0.08); // Elemental Fire (CB amber-orange)
        if (s == 5) return vec3(0.34, 0.74, 0.96); // Elemental Frost (CB bright sky-blue)
        if (s == 6) return vec3(0.92, 0.84, 0.22); // Elemental Storm (CB high-vis yellow)
        return vec3(0.76, 0.92, 0.96);             // Elemental Gale (CB pale cyan)
    }
    if (s == 0) return vec3(0.18, 0.94, 0.28); // Necrotic (toxic emerald-lime)
    if (s == 1) return vec3(0.98, 0.16, 0.86); // Wild Surge (electric magenta)
    if (s == 2) return vec3(0.24, 0.96, 0.74); // Anima Grace (mint-gold)
    if (s == 3) return vec3(0.95, 0.12, 0.24); // Void Haze (deep crimson)
    if (s == 4) return vec3(1.00, 0.42, 0.14); // Elemental Fire (pyro orange)
    if (s == 5) return vec3(0.32, 0.85, 1.00); // Elemental Frost (cryo cyan)
    if (s == 6) return vec3(0.72, 0.56, 1.00); // Elemental Storm (electric violet)
    return vec3(0.58, 0.96, 0.84);             // Elemental Gale (wind mint)
}

// Geometric hazard hatching in Colorblind Mode so impurities remain unmistakable even in grayscale!
float evalImpurityPattern(vec2 groundPos, float slotNorm, float time) {
    int s = int(floor(slotNorm * 255.0 / 32.0 + 0.5)) - 1;
    if (s < 0) return 0.0;
    if (s == 0) {
        // Slot 0 (Necrotic): Diagonal /// hazard stripes
        float stripe = abs(fract((groundPos.x + groundPos.y) * 0.45) - 0.5);
        return smoothstep(0.16, 0.06, stripe) * 0.34 - 0.10;
    }
    if (s == 1 || s == 6) {
        // Slot 1 (Wild Surge) / Slot 6 (Storm): Ripple wave rings
        float wave = sin(groundPos.x * 1.9) * cos(groundPos.y * 1.9 - time * 2.2);
        return wave * 0.20;
    }
    if (s == 2 || s == 7) {
        // Slot 2 (Anima Grace) / Slot 7 (Gale): Smooth soft halo
        return 0.08;
    }
    if (s == 4 || s == 5) {
        // Elemental Fire / Frost: clean thermal wave bands
        float band = sin((groundPos.x - groundPos.y) * 1.4 - time * 1.8);
        return band * 0.14;
    }
    // Slot 3 (Void Haze): Crisp XXX diamond cross-hatch with dark obsidian wells
    float dA = abs(fract((groundPos.x + groundPos.y) * 0.50) - 0.5);
    float dB = abs(fract((groundPos.x - groundPos.y) * 0.50) - 0.5);
    float cross = max(smoothstep(0.14, 0.05, dA), smoothstep(0.14, 0.05, dB));
    return cross * 0.42 - 0.22;
}

vec3 evalEngineeringHue(float engCode, float cb) {
    // engCode packed in _ImpurityTex.b:
    // 0.95 = Pipe conduit, 0.80 = Arcane Duct, 0.65 = Filter wall/grate,
    // 0.45 = 0% Sealed barrier, 0.30 = Heavy stone, 0.15 = Wood/semi, 0.0 = Open conductive
    if (cb > 0.5) {
        if (engCode > 0.88) return vec3(0.90, 0.97, 1.00);
        if (engCode > 0.72) return vec3(1.00, 0.90, 0.34);
        if (engCode > 0.56) return vec3(0.36, 0.80, 1.00);
        if (engCode > 0.38) return vec3(0.10, 0.12, 0.20);
        if (engCode > 0.22) return vec3(0.28, 0.34, 0.50);
        if (engCode > 0.08) return vec3(0.86, 0.52, 0.12);
        return vec3(0.22, 0.52, 0.82);
    }
    if (engCode > 0.88) return vec3(0.24, 0.90, 1.00);
    if (engCode > 0.72) return vec3(0.98, 0.78, 0.26);
    if (engCode > 0.56) return vec3(0.32, 0.96, 0.74);
    if (engCode > 0.38) return vec3(0.42, 0.18, 0.56);
    if (engCode > 0.22) return vec3(0.28, 0.34, 0.50);
    if (engCode > 0.08) return vec3(0.76, 0.54, 0.28);
    return vec3(0.18, 0.62, 0.74);
}

vec3 sampleFlowTile(float frame, vec2 uv) {
    vec2 ij = vec2(mod(frame, 8.0), floor(frame / 8.0));
    return texture(_FlowAtlas, (ij + clamp(uv, 0.004, 0.996)) * 0.125).rgb;
}

void main() {
    float mapW = max(1.0, u._MapParams.x);
    float mapH = max(1.0, u._MapParams.y);
    float time = u._MapParams.z;
    float tier = u._MapParams.w; // 1 = Enhanced, 2 = Ultra

    float subMode = u._SubParams.x; // 0 = Flow & Density, 1 = Impurities, 2 = Ducts & Walls
    float baseOpacity = u._SubParams.y;
    float cb = u._SubParams.z;      // 1 = Colorblind-safe palette & hazard hatching

    if (vGround.x < 0.0 || vGround.y < 0.0 || vGround.x > mapW || vGround.y > mapH) discard;

    int w = int(mapW);
    int h = int(mapH);
    // Exact cell center lookup (matches solver.CellToIndex(x, z) directly, zero CPU row reversal)
    int cx = clamp(int(floor(vGround.x)), 0, w - 1);
    int cz = clamp(int(floor(vGround.y)), 0, h - 1);
    vec4 impNearest = unpackUnorm4x8(aetherCells[(cz * w + cx) * 2 + 1]);

    // Bilinear sampling over cell centers (x + 0.5, z + 0.5) matching Texture2D FilterMode.Bilinear
    float fx = clamp(vGround.x - 0.5, 0.0, float(w - 1));
    float fz = clamp(vGround.y - 0.5, 0.0, float(h - 1));
    int x0 = int(floor(fx));
    int z0 = int(floor(fz));
    int x1 = min(w - 1, x0 + 1);
    int z1 = min(h - 1, z0 + 1);
    float tx = fx - float(x0);
    float tz = fz - float(z0);
    int i00 = (z0 * w + x0) * 2;
    int i10 = (z0 * w + x1) * 2;
    int i01 = (z1 * w + x0) * 2;
    int i11 = (z1 * w + x1) * 2;

    vec4 f00 = unpackUnorm4x8(aetherCells[i00]);
    vec4 f10 = unpackUnorm4x8(aetherCells[i10]);
    vec4 f01 = unpackUnorm4x8(aetherCells[i01]);
    vec4 f11 = unpackUnorm4x8(aetherCells[i11]);
    vec4 fld = mix(mix(f00, f10, tx), mix(f01, f11, tx), tz);
    if (fld.a <= 0.02) discard;

    float impSmoothG = 0.0;
    if (subMode <= 1.5) {
        float ig00 = unpackUnorm4x8(aetherCells[i00 + 1]).g;
        float ig10 = unpackUnorm4x8(aetherCells[i10 + 1]).g;
        float ig01 = unpackUnorm4x8(aetherCells[i01 + 1]).g;
        float ig11 = unpackUnorm4x8(aetherCells[i11 + 1]).g;
        impSmoothG = mix(mix(ig00, ig10, tx), mix(ig01, ig11, tx), tz);
    }

    float density = fld.r * 2.55;
    vec2 vel = (fld.gb - vec2(0.5)) * 2.0; // -1..+1 cells/step
    float speed = length(vel);

    vec3 col;
    float alpha = baseOpacity * fld.a;

    if (subMode > 1.5) {
        // Ducts & Walls engineering mode
        col = evalEngineeringHue(impNearest.b, cb);
        vec2 cellLocal = fract(vGround) - 0.5;
        float gridEdge = smoothstep(0.40, 0.49, max(abs(cellLocal.x), abs(cellLocal.y)));
        col = mix(col, col * 1.35 + vec3(0.08), gridEdge * 0.38);
        if (impNearest.b > 0.72 && tier >= 1.5) {
            // Animated pressurized pulse inside pipes & arcane ducts!
            float pipePulse = 0.80 + 0.28 * sin((vGround.x + vGround.y) * 2.4 - time * 6.5);
            col *= pipePulse;
        }
    } else if (subMode > 0.5) {
        // Impurities sub-mode
        float impStr = impSmoothG;
        if (impStr < 0.022) discard;
        vec3 impHue = evalImpurityHue(impNearest.r, cb);
        col = mix(vec3(0.14, 0.18, 0.25), impHue, clamp(impStr * 1.55, 0.0, 1.0));
        if (cb > 0.5) {
            col += evalImpurityPattern(vGround, impNearest.r, time) * clamp(impStr * 1.4, 0.2, 1.0);
        }
        alpha *= clamp(0.42 + impStr * 1.10, 0.0, 1.15);

        if (tier >= 1.5) {
            vec2 adv = vGround * 0.095 - vel * time * 1.45;
            float fClock = mod(time * 12.0, 64.0);
            vec3 caust = mix(sampleFlowTile(floor(fClock), fract(adv)), sampleFlowTile(mod(floor(fClock) + 1.0, 64.0), fract(adv)), fract(fClock));
            col += impHue * (caust.b * 0.45 + caust.r * 0.24) * clamp(impStr * 1.4, 0.0, 1.0);
        }
    } else {
        // Default: Flow & Density topography + dissolved impurity tinting
        col = evalDensityColor(density, cb);
        float impStr = impSmoothG;
        if (impNearest.r > 0.12 && impStr >= 0.065) {
            vec3 impHue = evalImpurityHue(impNearest.r, cb);
            col = mix(col, impHue, clamp(impStr * 0.62, 0.0, 0.54));
            if (cb > 0.5) {
                col += evalImpurityPattern(vGround, impNearest.r, time) * clamp(impStr * 1.15, 0.0, 0.85);
            }
        }

        // Subtle topographic isoline contours at key mana thresholds (50%, 100%, 135%, 175%)
        float iso = bell(fract(density * 2.5) - 0.5, 0.055) * 0.11;
        col += col * iso;

        if (tier >= 1.5) {
            // ULTRA: Live velocity-advected Navier-Stokes mana caustics & leyline shimmer!
            vec2 flowDir = speed > 0.008 ? (vel / speed) : vec2(0.7, 0.4);
            float advSpeed = clamp(speed * 3.8, 0.18, 1.65);
            vec2 uvA = fract(vGround * 0.062 - flowDir * (time * advSpeed * 0.22));
            vec2 uvB = fract(vGround * 0.115 - flowDir * (time * advSpeed * 0.36) + vec2(0.37, 0.61));
            float fClock = mod(time * 13.5, 64.0);
            vec3 cA = mix(sampleFlowTile(floor(fClock), uvA), sampleFlowTile(mod(floor(fClock) + 1.0, 64.0), uvA), fract(fClock));
            vec3 cB = sampleFlowTile(mod(floor(fClock) + 19.0, 64.0), uvB);

            float caustic = (cA.b * 0.62 + cB.r * 0.38);
            float crestBoost = smoothstep(0.85, 1.65, density);
            col += (col * 0.45 + vec3(0.18, 0.22, 0.30) * crestBoost) * (caustic - 0.22) * (0.42 + 0.45 * crestBoost);

            // Deep vacuum pockets get an eerie dark obsidian absorption vignette
            float vac = 1.0 - smoothstep(0.08, 0.46, density);
            alpha = mix(alpha, min(0.72, alpha * 1.28), vac);
        }
    }

    outColor = vec4(clamp(col, 0.0, 1.0), clamp(alpha, 0.0, 0.85));
}

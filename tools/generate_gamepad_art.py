#!/opt/homebrew/bin/python3
"""
Generate high-DPI (4x supersampled -> 256x256) Three Kingdoms metallic medallion
virtual gamepad textures for Undead Slayer ARM64.
Output: Assets/Resources/Gamepad/*.png
"""
import math
import os
from PIL import Image, ImageDraw, ImageFilter

OUT_DIR = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), "Assets", "Resources", "Gamepad")
SS = 1024  # 4x supersample canvas
OUT = 256  # final crisp RGBA texture
C = SS / 2.0


def lerp(a, b, t):
    return a + (b - a) * t


def clamp(v, lo=0.0, hi=1.0):
    return lo if v < lo else (hi if v > hi else v)


def smoothstep(e0, e1, x):
    t = clamp((x - e0) / (e1 - e0))
    return t * t * (3.0 - 2.0 * t)


def lerp_rgb(c1, c2, t):
    return (
        int(clamp(lerp(c1[0], c2[0], t), 0, 255)),
        int(clamp(lerp(c1[1], c2[1], t), 0, 255)),
        int(clamp(lerp(c1[2], c2[2], t), 0, 255)),
    )


def build_medallion_base(accent_bright, accent_deep, core_tint):
    """
    Build a 256x256 Three Kingdoms forged-iron & brushed-bronze metallic medallion base
    with drop shadow, 3D specular bevel ring, inner luminous rim, glossy obsidian core,
    and 4 cardinal bronze diamond studs.
    """
    # Render pixel shader at 512x512 then composite crisp 1024x1024 vector details
    S = 512
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    px = im.load()
    half = S * 0.5

    bronze_hi = (242, 206, 132)
    bronze_mid = (164, 126, 68)
    bronze_lo = (56, 42, 26)
    iron_dark = (20, 24, 32)

    for y in range(S):
        ny = (y - half + 0.5) / half
        for x in range(S):
            nx = (x - half + 0.5) / half
            r = math.hypot(nx, ny)
            if r > 0.99:
                continue

            # Top-left directional lighting scalar for 3D metallic bevel
            ang = math.atan2(ny, nx)
            light_dir = clamp((-nx * 0.68 - ny * 0.73) * 0.5 + 0.5)

            # Soft grounded outer drop shadow (offset slightly down-right)
            sh_r = math.hypot(nx - 0.018, ny - 0.032)
            shadow_a = (1.0 - smoothstep(0.84, 0.985, sh_r)) * 0.58

            # Outer silhouette mask (r <= 0.895)
            outer_mask = 1.0 - smoothstep(0.880, 0.896, r)
            if outer_mask <= 0.001:
                if shadow_a > 0.002:
                    px[x, y] = (0, 0, 0, int(shadow_a * 255))
                continue

            # Dark iron outer border (0.858 .. 0.895)
            # Brushed bronze-gold metallic bevel ring (0.768 .. 0.865)
            # Inner energy accent groove (0.732 .. 0.774)
            # Glossy dark lacquer core (0.0 .. 0.742)
            if r >= 0.768:
                # Metallic bevel profile across ring thickness
                ring_t = clamp((r - 0.768) / (0.868 - 0.768))
                bevel_arch = math.sin(ring_t * math.pi)
                # Specular metallic sheen peaking on top-left & opposite secondary bounce
                spec = pow(light_dir, 2.2) * 0.85 + pow(1.0 - light_dir, 4.0) * 0.22
                # Subtle brushed concentric micro-grain
                grain = 0.04 * math.sin(r * 190.0)
                m = clamp(bevel_arch * 0.55 + spec * 0.58 + grain)
                if m > 0.55:
                    col = lerp_rgb(bronze_mid, bronze_hi, (m - 0.55) / 0.45)
                else:
                    col = lerp_rgb(bronze_lo, bronze_mid, m / 0.55)
                # Dark forged iron rim edge
                edge_dark = smoothstep(0.852, 0.884, r)
                col = lerp_rgb(col, (18, 16, 14), edge_dark * 0.82)
                # Inner dark groove separating bezel & glow rim
                in_groove = 1.0 - smoothstep(0.768, 0.785, r)
                col = lerp_rgb(col, (22, 18, 14), in_groove * 0.65)
                alpha = 0.96
            elif r >= 0.728:
                # Luminous colored energy hairline ring
                rt = clamp((r - 0.728) / (0.768 - 0.728))
                glow_band = math.sin(rt * math.pi)
                col = lerp_rgb(accent_deep, accent_bright, clamp(glow_band * 0.85 + light_dir * 0.25))
                alpha = 0.94
            else:
                # Deep obsidian-lacquer core with radial vignette + colored bottom aura + top glass gloss
                rad_t = clamp(r / 0.728)
                base_core = lerp_rgb(core_tint, iron_dark, smoothstep(0.15, 0.95, rad_t))

                # Colored bottom internal energy aura
                bottom_aura = smoothstep(-0.15, 0.85, ny) * smoothstep(0.20, 0.72, r) * 0.68
                col = lerp_rgb(base_core, accent_bright, bottom_aura)

                # Inner rim ambient glow bleed
                rim_bleed = smoothstep(0.56, 0.728, r) * 0.42
                col = lerp_rgb(col, accent_deep, rim_bleed)

                # Crisp curved top glass crescent highlight (classic polished gem/lacquer look)
                glass_d = math.hypot(nx * 0.92, (ny + 0.36) * 1.38)
                glass = (1.0 - smoothstep(0.32, 0.54, glass_d)) * smoothstep(0.08, -0.58, ny) * 0.28
                col = lerp_rgb(col, (245, 250, 255), glass)

                # Subtle concentric carved circle watermark inside core
                etch = math.exp(-((r - 0.58) / 0.012) ** 2) * 0.14
                col = lerp_rgb(col, bronze_hi, etch)

                alpha = 0.82 + 0.12 * rad_t

            # Blend medallion edge over drop shadow cleanly
            a_final = clamp(alpha * outer_mask + shadow_a * (1.0 - outer_mask))
            if outer_mask < 0.999 and a_final > 1e-4:
                w_fg = (alpha * outer_mask) / a_final
                col = (
                    int(col[0] * w_fg),
                    int(col[1] * w_fg),
                    int(col[2] * w_fg),
                )
            px[x, y] = (col[0], col[1], col[2], int(a_final * 255))

    # Upscale base smoothly to 1024 for crisp 4x supersampled ornate studs & iconography
    canvas = im.resize((SS, SS), Image.Resampling.BICUBIC)
    draw = ImageDraw.Draw(canvas, "RGBA")

    # 4 cardinal bronze-gold diamond rivets on the metallic bezel
    stud_r = SS * 0.410
    d_sz = SS * 0.025
    for angle_deg in (0, 90, 180, 270):
        a = math.radians(angle_deg)
        sx = C + math.cos(a) * stud_r
        sy = C + math.sin(a) * stud_r
        # Outer dark socket
        pts_out = [(sx, sy - d_sz * 1.25), (sx + d_sz * 1.25, sy), (sx, sy + d_sz * 1.25), (sx - d_sz * 1.25, sy)]
        draw.polygon(pts_out, fill=(28, 22, 16, 230))
        # Inner gold diamond
        pts_in = [(sx, sy - d_sz * 0.82), (sx + d_sz * 0.82, sy), (sx, sy + d_sz * 0.82), (sx - d_sz * 0.82, sy)]
        draw.polygon(pts_in, fill=(248, 220, 148, 255))
        # Specular dot
        draw.ellipse((sx - d_sz * 0.35, sy - d_sz * 0.45, sx + d_sz * 0.15, sy + d_sz * 0.05), fill=(255, 248, 225, 220))

    return canvas


def draw_glow_shape(canvas, draw_fn, glow_color, main_color, hi_color, blur_radius=18):
    """Draw a sharp vector emblem with soft colored outer glow, dark ink contour, and bright core."""
    glow_layer = Image.new("RGBA", (SS, SS), (0, 0, 0, 0))
    gd = ImageDraw.Draw(glow_layer, "RGBA")
    draw_fn(gd, glow_color, expand=10)
    glow_layer = glow_layer.filter(ImageFilter.GaussianBlur(blur_radius))
    canvas.alpha_composite(glow_layer)

    contour = Image.new("RGBA", (SS, SS), (0, 0, 0, 0))
    cd = ImageDraw.Draw(contour, "RGBA")
    draw_fn(cd, (10, 14, 20, 210), expand=8)
    contour = contour.filter(ImageFilter.GaussianBlur(3))
    canvas.alpha_composite(contour)

    fg = Image.new("RGBA", (SS, SS), (0, 0, 0, 0))
    fd = ImageDraw.Draw(fg, "RGBA")
    draw_fn(fd, main_color, expand=0)
    draw_fn(fd, hi_color, expand=-10)
    canvas.alpha_composite(fg)


def make_dodge_button():
    canvas = build_medallion_base(
        accent_bright=(92, 228, 255),
        accent_deep=(24, 118, 178),
        core_tint=(22, 42, 62),
    )

    # Upper-center sweeping wind-dash / double crescent afterimage icon (leaves lower area for "闪避")
    cy = SS * 0.39
    cx = SS * 0.50

    def draw_wind_dash(d, col, expand=0):
        # Sweeping aerodynamic motion ribbons + forward dash chevron
        e = expand
        # Upper sweeping wind blade
        d.polygon([
            (cx - 195 - e, cy - 30 - e * 0.3),
            (cx + 15, cy - 108 - e),
            (cx + 165 + e, cy - 22),
            (cx + 40, cy - 52 + e * 0.4),
            (cx - 130, cy + 5 + e * 0.5),
        ], fill=col)
        # Middle swift dash arrow-wing
        d.polygon([
            (cx - 215 - e, cy + 40),
            (cx + 55, cy - 24 - e * 0.6),
            (cx + 205 + e, cy + 28),
            (cx + 68, cy + 78 + e * 0.8),
            (cx + 102, cy + 26),
            (cx - 155, cy + 72 + e * 0.5),
        ], fill=col)
        # Speed streak accent line
        if e >= -5:
            d.rounded_rectangle(
                (cx - 185 - e * 0.4, cy + 92 - e * 0.4, cx - 20 + e * 0.4, cy + 114 + e * 0.4),
                radius=12, fill=col
            )

    draw_glow_shape(
        canvas,
        draw_wind_dash,
        glow_color=(72, 224, 255, 220),
        main_color=(148, 240, 255, 255),
        hi_color=(242, 252, 255, 255),
        blur_radius=20,
    )
    return canvas.resize((OUT, OUT), Image.Resampling.LANCZOS)


def make_charge_button():
    canvas = build_medallion_base(
        accent_bright=(255, 210, 74),
        accent_deep=(184, 108, 22),
        core_tint=(56, 36, 18),
    )

    cy = SS * 0.40
    cx = SS * 0.50

    def draw_ex_blade(d, col, expand=0):
        e = expand
        # Vertical heroic broadsword silhouette + radiant 4-point solar aura burst
        # Blade tip & body
        d.polygon([
            (cx, cy - 175 - e),
            (cx + 42 + e * 0.6, cy - 95),
            (cx + 32 + e * 0.5, cy + 52),
            (cx - 32 - e * 0.5, cy + 52),
            (cx - 42 - e * 0.6, cy - 95),
        ], fill=col)
        # Ornate curved crossguard
        d.polygon([
            (cx - 108 - e, cy + 44 - e * 0.4),
            (cx, cy + 26 - e * 0.4),
            (cx + 108 + e, cy + 44 - e * 0.4),
            (cx + 82 + e * 0.5, cy + 76 + e * 0.4),
            (cx - 82 - e * 0.5, cy + 76 + e * 0.4),
        ], fill=col)
        # Hilt & pommel
        d.rounded_rectangle((cx - 18 - e * 0.3, cy + 72, cx + 18 + e * 0.3, cy + 128 + e * 0.5), radius=10, fill=col)
        # Radiating energy wings left & right
        for s in (-1, 1):
            d.polygon([
                (cx + s * (68 - e * 0.2), cy - 42),
                (cx + s * (182 + e), cy - 88 - e * 0.3),
                (cx + s * (135 + e * 0.6), cy - 16),
                (cx + s * (170 + e), cy + 14),
                (cx + s * (64 - e * 0.2), cy + 6),
            ], fill=col)

    draw_glow_shape(
        canvas,
        draw_ex_blade,
        glow_color=(255, 196, 48, 235),
        main_color=(255, 224, 118, 255),
        hi_color=(255, 250, 224, 255),
        blur_radius=20,
    )
    return canvas.resize((OUT, OUT), Image.Resampling.LANCZOS)


def make_grab_button():
    canvas = build_medallion_base(
        accent_bright=(255, 102, 72),
        accent_deep=(172, 34, 28),
        core_tint=(58, 22, 24),
    )

    cy = SS * 0.41
    cx = SS * 0.50

    def draw_grapple_emblem(d, col, expand=0):
        e = expand
        # Symmetrical fierce twin iron-claw pincers closing around a central crimson energy core
        # Immediately reads as "擒拿 / 抓投" with crisp bold silhouette
        for s in (-1, 1):
            # Upper curved talon gripping inward
            d.polygon([
                (cx + s * (168 + e), cy - 28),
                (cx + s * (132 + e * 0.6), cy - 118 - e * 0.6),
                (cx + s * (42 - e * 0.3), cy - 142 - e * 0.6),
                (cx + s * (16 - e * 0.2), cy - 92),
                (cx + s * (88 + e * 0.2), cy - 78),
                (cx + s * (112 + e * 0.3), cy - 16),
            ], fill=col)
            # Lower curved talon gripping inward
            d.polygon([
                (cx + s * (168 + e), cy + 16),
                (cx + s * (134 + e * 0.6), cy + 106 + e * 0.6),
                (cx + s * (46 - e * 0.3), cy + 132 + e * 0.6),
                (cx + s * (22 - e * 0.2), cy + 84),
                (cx + s * (90 + e * 0.2), cy + 72),
                (cx + s * (114 + e * 0.3), cy + 8),
            ], fill=col)
            # Outer gauntlet knuckle ridge
            d.polygon([
                (cx + s * (126 + e * 0.3), cy - 42),
                (cx + s * (186 + e), cy - 6),
                (cx + s * (126 + e * 0.3), cy + 32),
            ], fill=col)
        # Central locked target diamond core being crushed
        r = 56 + e * 0.5
        d.polygon([
            (cx, cy - r),
            (cx + r * 0.85, cy),
            (cx, cy + r),
            (cx - r * 0.85, cy),
        ], fill=col)

    draw_glow_shape(
        canvas,
        draw_grapple_emblem,
        glow_color=(255, 76, 48, 235),
        main_color=(255, 178, 140, 255),
        hi_color=(255, 246, 236, 255),
        blur_radius=20,
    )
    return canvas.resize((OUT, OUT), Image.Resampling.LANCZOS)


def make_jump_button():
    canvas = build_medallion_base(
        accent_bright=(92, 238, 152),
        accent_deep=(24, 138, 78),
        core_tint=(20, 48, 36),
    )

    cy = SS * 0.41
    cx = SS * 0.50

    def draw_jump_chevrons(d, col, expand=0):
        e = expand
        # Twin soaring upward wing chevrons
        for dy, w, h in ((-56, 156, 76), (34, 130, 64)):
            d.polygon([
                (cx, cy + dy - h - e),
                (cx + w + e, cy + dy + 24 + e * 0.3),
                (cx + w * 0.72, cy + dy + 56 + e * 0.5),
                (cx, cy + dy - h * 0.32 + e * 0.3),
                (cx - w * 0.72, cy + dy + 56 + e * 0.5),
                (cx - w - e, cy + dy + 24 + e * 0.3),
            ], fill=col)

    draw_glow_shape(
        canvas,
        draw_jump_chevrons,
        glow_color=(72, 238, 146, 225),
        main_color=(160, 250, 198, 255),
        hi_color=(240, 255, 246, 255),
        blur_radius=20,
    )
    return canvas.resize((OUT, OUT), Image.Resampling.LANCZOS)


def make_joystick_base():
    S = 512
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    px = im.load()
    half = S * 0.5

    bronze_hi = (238, 204, 134)
    bronze_mid = (154, 122, 74)
    bronze_lo = (58, 46, 32)

    for y in range(S):
        ny = (y - half + 0.5) / half
        for x in range(S):
            nx = (x - half + 0.5) / half
            r = math.hypot(nx, ny)
            if r > 0.98:
                continue
            light_dir = clamp((-nx * 0.65 - ny * 0.76) * 0.5 + 0.5)

            outer_mask = 1.0 - smoothstep(0.92, 0.96, r)
            if outer_mask <= 0.001:
                continue

            if r >= 0.855:
                # Sleek thin bronze-gold outer compass ring
                rt = clamp((r - 0.855) / (0.945 - 0.855))
                arch = math.sin(rt * math.pi)
                m = clamp(arch * 0.55 + light_dir * 0.50)
                col = lerp_rgb(bronze_lo, bronze_hi, m)
                alpha = 0.88 * outer_mask
            else:
                # Translucent obsidian compass interior with soft inner rim & faint cross ring
                inner_rim = math.exp(-((r - 0.56) / 0.010) ** 2) * 0.22
                edge_glow = smoothstep(0.72, 0.855, r) * 0.25
                col = lerp_rgb((12, 16, 24), bronze_mid, clamp(inner_rim + edge_glow))
                alpha = (0.34 + 0.22 * smoothstep(0.35, 0.855, r) + inner_rim * 0.55)

            px[x, y] = (col[0], col[1], col[2], int(clamp(alpha) * 255))

    canvas = im.resize((SS, SS), Image.Resampling.BICUBIC)
    d = ImageDraw.Draw(canvas, "RGBA")

    # 4 engraved golden directional chevrons (N, S, E, W)
    chev_r = SS * 0.375
    cw = SS * 0.036
    ch = SS * 0.024
    for deg in (0, 90, 180, 270):
        a = math.radians(deg)
        ca, sa = math.cos(a), math.sin(a)
        px_c = C + ca * chev_r
        py_c = C + sa * chev_r
        # Outward tip + 2 side wings
        tip = (px_c + ca * ch, py_c + sa * ch)
        left = (px_c - sa * cw - ca * ch * 0.5, py_c + ca * cw - sa * ch * 0.5)
        right = (px_c + sa * cw - ca * ch * 0.5, py_c - ca * cw - sa * ch * 0.5)
        d.polygon([tip, left, right], fill=(238, 206, 138, 175))

    return canvas.resize((OUT, OUT), Image.Resampling.LANCZOS)


def make_joystick_dir_glow():
    """Golden luminous directional crescent arc along +Y (top), rotated at runtime."""
    S = 256
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    px = im.load()
    half = S * 0.5
    for y in range(S):
        ny = (y - half + 0.5) / half
        for x in range(S):
            nx = (x - half + 0.5) / half
            r = math.hypot(nx, ny)
            if r < 0.62 or r > 0.99:
                continue
            # Top direction = (0, -1) in image coords
            ang_dot = clamp(-ny / max(r, 1e-5))
            arc = smoothstep(0.62, 0.96, ang_dot)
            band = math.exp(-((r - 0.885) / 0.068) ** 2)
            a = clamp(arc * band * 0.95)
            if a > 0.004:
                col = lerp_rgb((255, 176, 56), (255, 246, 204), clamp(band * arc))
                px[x, y] = (col[0], col[1], col[2], int(a * 255))
    return im


def make_joystick_knob():
    S = 512
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    px = im.load()
    half = S * 0.5

    bronze_hi = (250, 222, 152)
    bronze_mid = (172, 136, 78)
    bronze_lo = (60, 46, 28)

    for y in range(S):
        ny = (y - half + 0.5) / half
        for x in range(S):
            nx = (x - half + 0.5) / half
            r = math.hypot(nx, ny)
            if r > 0.98:
                continue
            light_dir = clamp((-nx * 0.68 - ny * 0.73) * 0.5 + 0.5)

            sh_r = math.hypot(nx - 0.03, ny - 0.05)
            shadow_a = (1.0 - smoothstep(0.76, 0.97, sh_r)) * 0.55

            mask = 1.0 - smoothstep(0.84, 0.87, r)
            if mask <= 0.001:
                if shadow_a > 0.002:
                    px[x, y] = (0, 0, 0, int(shadow_a * 255))
                continue

            if r >= 0.71:
                rt = clamp((r - 0.71) / (0.855 - 0.71))
                arch = math.sin(rt * math.pi)
                m = clamp(arch * 0.50 + pow(light_dir, 1.8) * 0.62)
                col = lerp_rgb(bronze_lo, bronze_hi, m)
                alpha = 0.98
            else:
                # Concave forged-steel thumb cup with opposite-lit inner slope
                inv_light = 1.0 - light_dir
                cup = clamp(0.28 + inv_light * 0.35 * (r / 0.71))
                col = lerp_rgb((28, 34, 46), (110, 122, 140), cup)
                # Subtle golden center diamond highlight
                dm = abs(nx) + abs(ny)
                if dm < 0.22:
                    dt = 1.0 - smoothstep(0.14, 0.22, dm)
                    col = lerp_rgb(col, bronze_hi, dt * 0.88)
                # Subtle top gloss
                gloss = smoothstep(0.15, -0.60, ny) * (1.0 - smoothstep(0.45, 0.70, r)) * 0.22
                col = lerp_rgb(col, (240, 246, 255), gloss)
                alpha = 0.95

            a_final = clamp(alpha * mask + shadow_a * (1.0 - mask))
            if mask < 0.999 and a_final > 1e-4:
                w_fg = (alpha * mask) / a_final
                col = (int(col[0] * w_fg), int(col[1] * w_fg), int(col[2] * w_fg))
            px[x, y] = (col[0], col[1], col[2], int(a_final * 255))

    return im.resize((OUT, OUT), Image.Resampling.LANCZOS)


def make_pressed_glow():
    S = 256
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    px = im.load()
    half = S * 0.5
    for y in range(S):
        ny = (y - half + 0.5) / half
        for x in range(S):
            nx = (x - half + 0.5) / half
            r = math.hypot(nx, ny)
            if r > 0.99:
                continue
            ring = math.exp(-((r - 0.84) / 0.085) ** 2)
            inner = (1.0 - smoothstep(0.0, 0.84, r)) * 0.26
            a = clamp(ring * 0.92 + inner)
            if a > 0.004:
                col = lerp_rgb((255, 208, 86), (255, 252, 232), clamp(ring))
                px[x, y] = (col[0], col[1], col[2], int(a * 255))
    return im


def main():
    os.makedirs(OUT_DIR, exist_ok=True)
    assets = {
        "joy_base.png": make_joystick_base,
        "joy_dir_glow.png": make_joystick_dir_glow,
        "joy_knob.png": make_joystick_knob,
        "btn_medallion_dodge.png": make_dodge_button,
        "btn_medallion_charge.png": make_charge_button,
        "btn_medallion_grab.png": make_grab_button,
        "btn_medallion_jump.png": make_jump_button,
        "btn_pressed_glow.png": make_pressed_glow,
    }
    for name, fn in assets.items():
        path = os.path.join(OUT_DIR, name)
        img = fn()
        img.save(path, "PNG", optimize=True)
        print(f"Generated {name:26s} ({os.path.getsize(path):6d} B)")


if __name__ == "__main__":
    main()

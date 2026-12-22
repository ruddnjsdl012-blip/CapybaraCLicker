"""귤 왕국의 그림 조각을 SVG로 그리는 함수 모음. 조각은 모두 200×200 칸 안에 그린다."""

import math

INK = "#4b2e1e"
ORANGE, ORANGE_DARK, ORANGE_LIGHT = "#ff9f2e", "#ee7d14", "#ffc766"
LEAF, LEAF_DARK, LEAF_LIGHT = "#5fb548", "#3d8b3a", "#93d56a"
WOOD, WOOD_DARK, WOOD_LIGHT = "#b9773f", "#8f5528", "#d99a5b"


def group(content, x=0, y=0, scale=1.0, rotate=0, opacity=1.0):
    return (
        f'<g transform="translate({x:.1f} {y:.1f}) scale({scale:.4f}) rotate({rotate})" opacity="{opacity}">'
        f"{content}</g>"
    )


def path(d, fill="none", stroke=INK, width=5, extra=""):
    return (
        f'<path d="{d}" fill="{fill}" stroke="{stroke}" stroke-width="{width}" '
        f'stroke-linejoin="round" stroke-linecap="round" {extra}/>'
    )


def ellipse(cx, cy, rx, ry, fill, stroke=INK, width=5, extra=""):
    return f'<ellipse cx="{cx}" cy="{cy}" rx="{rx}" ry="{ry}" fill="{fill}" stroke="{stroke}" stroke-width="{width}" {extra}/>'


def rect(x, y, w, h, fill, radius=0, stroke=INK, width=5, extra=""):
    return (
        f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="{radius}" fill="{fill}" '
        f'stroke="{stroke}" stroke-width="{width}" stroke-linejoin="round" {extra}/>'
    )


def shadow(cx, cy, rx, ry=None):
    return ellipse(cx, cy, rx, ry or rx * 0.18, "#2b1a10", "none", 0, 'opacity="0.18"')


def tangerine(cx, cy, r, body=ORANGE, dark=ORANGE_DARK, light=ORANGE_LIGHT, width=None):
    w = width or max(2.0, r * 0.12)
    leaf = (
        f"M {cx} {cy - r * 0.78} C {cx + r * 0.2} {cy - r * 1.35}, {cx + r * 0.85} {cy - r * 1.4}, "
        f"{cx + r * 0.95} {cy - r * 1.02} C {cx + r * 0.7} {cy - r * 0.7}, {cx + r * 0.25} {cy - r * 0.65}, {cx} {cy - r * 0.78} Z"
    )
    return (
        ellipse(cx, cy, r, r * 0.92, body, INK, w)
        + f'<path d="M {cx - r * 0.62} {cy + r * 0.52} A {r * 0.86} {r * 0.8} 0 0 0 {cx + r * 0.83} {cy - r * 0.1} '
        f'A {r * 1.15} {r * 1.0} 0 0 1 {cx - r * 0.62} {cy + r * 0.52} Z" fill="{dark}" opacity="0.75"/>'
        + f'<ellipse cx="{cx - r * 0.38}" cy="{cy - r * 0.36}" rx="{r * 0.24}" ry="{r * 0.16}" fill="{light}" transform="rotate(-32 {cx - r * 0.38} {cy - r * 0.36})"/>'
        + path(leaf, LEAF, INK, w)
        + path(f"M {cx} {cy - r * 0.72} L {cx - r * 0.06} {cy - r * 1.05}", "none", INK, w * 1.2)
    )


def sparkle(cx, cy, r, fill="#fff6c9", stroke="none", width=0):
    k = r * 0.2
    d = (
        f"M {cx} {cy - r} Q {cx + k} {cy - k} {cx + r} {cy} Q {cx + k} {cy + k} {cx} {cy + r} "
        f"Q {cx - k} {cy + k} {cx - r} {cy} Q {cx - k} {cy - k} {cx} {cy - r} Z"
    )
    return path(d, fill, stroke, width)


def crown_blob(cx, cy, rx, ry, bumps, fill, stroke=INK, width=5):
    """둥근 혹이 이어진 나뭇잎 덩어리."""
    points = []
    for i in range(bumps):
        a = 2 * math.pi * i / bumps - math.pi / 2
        points.append((cx + rx * math.cos(a), cy + ry * math.sin(a)))
    d = f"M {points[0][0]:.1f} {points[0][1]:.1f} "
    for i in range(1, bumps + 1):
        x, y = points[i % bumps]
        px, py = points[i - 1]
        r = math.hypot(x - px, y - py) * 0.58
        d += f"A {r:.1f} {r:.1f} 0 0 1 {x:.1f} {y:.1f} "
    return path(d + "Z", fill, stroke, width)


def tree(fruits=6, leaf=LEAF, light=LEAF_LIGHT, dark=LEAF_DARK, withered=False):
    trunk = path("M 84 178 C 92 150, 90 130, 86 110 L 114 110 C 110 130, 110 150, 118 178 Z", WOOD, INK, 5)
    trunk += path("M 98 170 C 101 150, 100 138, 98 126", "none", WOOD_DARK, 4)
    if withered:
        branches = path("M 100 118 C 98 90, 80 78, 60 66 M 100 112 C 104 84, 122 74, 142 58 M 92 92 C 86 76, 90 60, 96 44", "none", INK, 17)
        inner = path("M 100 118 C 98 90, 80 78, 60 66 M 100 112 C 104 84, 122 74, 142 58 M 92 92 C 86 76, 90 60, 96 44", "none", WOOD, 8)
        leaves = ""
        for x, y, r in ((58, 62, -30), (144, 54, 25), (97, 40, 5), (124, 72, 60)):
            leaves += f'<g transform="translate({x} {y}) rotate({r})">' + path("M 0 0 C 6 -14, 20 -14, 26 -4 C 18 6, 8 6, 0 0 Z", "#c9a24e", INK, 3.5) + "</g>"
        return shadow(100, 180, 50) + branches + trunk + inner + leaves + tangerine(74, 88, 11)
    crown = crown_blob(100, 72, 58, 44, 9, leaf)
    crown += f'<path d="M 52 60 A 52 40 0 0 1 104 26 A 60 46 0 0 0 62 76 Z" fill="{light}" opacity="0.8"/>'
    crown += f'<path d="M 60 104 A 60 44 0 0 0 158 84 A 74 50 0 0 1 60 104 Z" fill="{dark}" opacity="0.55"/>'
    spots = [(70, 62), (104, 48), (134, 70), (92, 88), (124, 98), (64, 92), (112, 72), (84, 38)]
    return shadow(100, 180, 50) + trunk + crown + "".join(tangerine(x, y, 11) for x, y in spots[:fruits])


def duck(hat=True):
    body = path("M 40 128 C 36 160, 66 176, 104 174 C 146 172, 170 152, 172 112 C 158 120, 146 118, 134 112 C 118 104, 60 100, 40 128 Z", "#ffd257")
    body += path("M 92 134 C 104 120, 134 122, 144 136 C 132 152, 104 152, 92 134 Z", "#f7b733", INK, 4)
    head = ellipse(72, 86, 40, 37, "#ffd257")
    beak = path("M 40 86 C 20 82, 10 92, 14 100 C 26 108, 42 104, 48 98 Z", "#ff8b2b")
    face = ellipse(60, 78, 5.5, 7, INK, "none", 0) + ellipse(74, 98, 9, 6, "#ff9d8a", "none", 0) + ellipse(58, 75, 2, 2.4, "#fff", "none", 0)
    hats = ""
    if hat:
        hats = path("M 46 56 C 50 22, 96 20, 104 54 Z", "#f0cf82") + path("M 26 60 C 50 46, 104 44, 128 58 C 108 70, 48 72, 26 60 Z", "#f7dd9c")
        hats += path("M 48 52 C 66 46, 88 46, 103 51", "none", "#e0643c", 7)
    basket = path("M 108 156 L 184 156 L 174 190 L 118 190 Z", WOOD_LIGHT) + path("M 112 168 L 180 168 M 132 158 L 134 188 M 158 158 L 156 188", "none", WOOD_DARK, 3.5)
    fruit = tangerine(128, 146, 14) + tangerine(162, 146, 14) + tangerine(145, 136, 14)
    return shadow(104, 188, 74) + body + head + beak + face + hats + fruit + basket


def greenhouse():
    base = path("M 20 172 L 20 96 C 20 40, 180 40, 180 96 L 180 172 Z", "#d9f4f0")
    inside = "".join(group(tree(4), 22 + i * 46, 92, 0.42) for i in range(3))
    glass = path("M 20 172 L 20 96 C 20 40, 180 40, 180 96 L 180 172 Z", "#bfeeea", INK, 5, 'fill-opacity="0.35"')
    frame = path("M 73 60 L 73 170 M 127 60 L 127 170 M 23 100 L 177 100", "none", "#ffffff", 9) + path("M 73 60 L 73 170 M 127 60 L 127 170 M 23 100 L 177 100", "none", "#7fb9b4", 4)
    shine = path("M 34 92 C 36 74, 46 64, 58 60", "none", "#ffffff", 7, 'opacity="0.9"')
    door = rect(84, 126, 32, 46, WOOD_LIGHT, 5, INK, 4) + ellipse(109, 150, 3, 3, INK, "none", 0)
    foot = rect(12, 168, 176, 14, WOOD, 6)
    return shadow(100, 184, 90) + base + inside + glass + frame + shine + door + foot


def juicer():
    wall = rect(30, 92, 140, 86, "#ffe9c4", 6)
    counter = rect(22, 134, 156, 16, WOOD_LIGHT, 6)
    roof = ""
    for i in range(6):
        x = 18 + i * 27.4
        color = ORANGE if i % 2 == 0 else "#fff7e8"
        roof += path(f"M {x + 8 - i * 1.0:.1f} 62 L {x + 28 - i * 1.0:.1f} 62 L {x + 27.4:.1f} 96 A 13.7 12 0 0 1 {x:.1f} 96 Z", color, INK, 4)
    glass = path("M 56 108 L 84 108 L 80 134 L 60 134 Z", "#fff", INK, 4) + path("M 58 116 L 82 116 L 79.4 132 L 60.6 132 Z", ORANGE, "none", 0) + path("M 72 108 L 80 94", "none", "#e0643c", 5)
    pile = tangerine(116, 124, 12) + tangerine(142, 124, 12) + tangerine(129, 113, 12)
    panel = rect(44, 156, 112, 16, "#fbd38a", 5, INK, 3)
    sign = tangerine(100, 40, 30) + path("M 122 24 L 138 2", "none", INK, 11) + path("M 122 24 L 138 2", "none", "#e0643c", 5)
    return shadow(100, 182, 86) + wall + roof + glass + pile + counter + panel + sign


def spa():
    rocks = ""
    for x, y, rx, ry, c in ((30, 140, 24, 20, "#a9adb5"), (62, 120, 24, 18, "#bcc0c7"), (102, 114, 26, 18, "#a9adb5"), (142, 120, 24, 18, "#bcc0c7"), (172, 140, 22, 20, "#a9adb5")):
        rocks += ellipse(x, y, rx, ry, c) + ellipse(x - rx * 0.25, y - ry * 0.4, rx * 0.35, ry * 0.2, "#e3e6ea", "none", 0)
    water = ellipse(100, 150, 78, 30, "#7fdccf") + ellipse(92, 144, 52, 14, "#b9f1e6", "none", 0)
    fruit = tangerine(68, 148, 13) + tangerine(108, 158, 13) + tangerine(138, 144, 12)
    front = "".join(ellipse(x, y, rx, 13, c) for x, y, rx, c in ((38, 172, 22, "#bcc0c7"), (80, 180, 24, "#a9adb5"), (124, 180, 24, "#bcc0c7"), (164, 171, 21, "#a9adb5")))
    steam = "".join(
        path(f"M {x} 96 C {x - 14} 80, {x + 14} 66, {x} 48 C {x - 10} 36, {x + 6} 28, {x + 2} 18", "none", "#ffffff", 11, 'opacity="0.95"')
        + path(f"M {x} 96 C {x - 14} 80, {x + 14} 66, {x} 48 C {x - 10} 36, {x + 6} 28, {x + 2} 18", "none", "#ffb86b", 4)
        for x in (66, 100, 134)
    )
    return shadow(100, 188, 90) + rocks + water + fruit + front + steam


def train():
    car = rect(8, 104, 62, 48, WOOD_LIGHT, 6) + tangerine(24, 96, 13) + tangerine(52, 96, 13) + tangerine(38, 86, 13) + rect(6, 104, 66, 12, WOOD, 5)
    engine = rect(82, 92, 82, 60, "#ff7f50", 12) + rect(82, 124, 82, 12, "#ffd257", 0, "none", 0) + rect(82, 92, 82, 60, "none", 12)
    cabin = rect(78, 54, 46, 98, "#f2643d", 8) + rect(86, 68, 28, 28, "#cdf2f5", 6, INK, 4) + rect(70, 44, 62, 14, "#c94a2b", 7)
    chimney = path("M 140 92 L 136 62 L 162 62 L 158 92 Z", "#6b4a3a") + rect(131, 52, 36, 13, "#8a6350", 6)
    nose = ellipse(166, 122, 12, 14, "#ffd257") + path("M 160 152 L 190 152 L 176 134 Z", "#6b4a3a")
    smoke = ellipse(158, 32, 15, 12, "#fff") + ellipse(138, 18, 11, 9, "#fff", INK, 4)
    wheels = "".join(ellipse(x, 160, r, r, "#6b4a3a") + ellipse(x, 160, r * 0.42, r * 0.42, "#ffd257", INK, 3) for x, r in ((22, 13), (56, 13), (98, 18), (142, 18)))
    link = path("M 70 142 L 84 142", "none", INK, 7)
    rail = path("M 4 182 L 196 182", "none", "#8a8f98", 7) + path("M 20 188 L 20 178 M 60 188 L 60 178 M 100 188 L 100 178 M 140 188 L 140 178 M 180 188 L 180 178", "none", WOOD_DARK, 6)
    return rail + smoke + car + link + engine + cabin + chimney + nose + wheels


def airship():
    balloon = ellipse(100, 72, 86, 54, ORANGE)
    balloon += path("M 100 18 C 70 40, 70 104, 100 126 C 130 104, 130 40, 100 18 Z", "#ffb950", INK, 4)
    balloon += path("M 100 18 C 40 30, 40 114, 100 126 M 100 18 C 160 30, 160 114, 100 126", "none", INK, 4)
    balloon += f'<ellipse cx="52" cy="46" rx="20" ry="9" fill="{ORANGE_LIGHT}" transform="rotate(-28 52 46)"/>'
    leaf = path("M 100 20 C 104 2, 126 -4, 138 6 C 130 20, 114 24, 100 20 Z", LEAF, INK, 4)
    fin = path("M 180 58 L 198 40 L 196 104 L 180 88 Z", "#e0643c")
    ropes = path("M 62 118 L 70 150 M 138 118 L 130 150 M 100 126 L 100 150", "none", INK, 4)
    gondola = path("M 58 148 L 142 148 L 132 182 L 68 182 Z", WOOD_LIGHT) + path("M 62 160 L 138 160", "none", WOOD_DARK, 4)
    fruit = tangerine(82, 142, 11) + tangerine(104, 140, 11) + tangerine(124, 143, 10)
    return group(fin + balloon + leaf + ropes + fruit + gondola, 6, 10, 0.94)


def worldtree():
    trunk = path("M 58 188 C 84 172, 82 136, 76 104 L 124 104 C 118 136, 118 172, 144 188 C 124 184, 112 186, 100 190 C 88 186, 78 184, 58 188 Z", "#c58a4c")
    trunk += path("M 92 176 C 98 150, 96 130, 92 114 M 110 172 C 106 152, 108 136, 110 120", "none", WOOD_DARK, 4)
    trunk += path("M 88 176 C 88 156, 112 156, 112 176 Z", "#5d3a22", INK, 4)
    crown = crown_blob(100, 68, 78, 50, 11, "#74c653")
    crown += f'<path d="M 34 54 A 70 46 0 0 1 104 14 A 80 52 0 0 0 48 72 Z" fill="#b4e67f" opacity="0.85"/>'
    crown += f'<path d="M 44 104 A 80 50 0 0 0 176 82 A 96 58 0 0 1 44 104 Z" fill="{LEAF_DARK}" opacity="0.45"/>'
    gold = "".join(tangerine(x, y, 12, "#ffd23f", "#f0a81c", "#fff3b0") for x, y in ((52, 60), (84, 40), (120, 46), (152, 66), (70, 88), (104, 76), (134, 96)))
    stars = sparkle(24, 26, 12) + sparkle(178, 22, 14) + sparkle(188, 116, 9) + sparkle(14, 104, 9)
    return shadow(100, 190, 62) + trunk + crown + gold + stars


def yuzu():
    glow = '<circle cx="100" cy="104" r="94" fill="#fff3b0" opacity="0.5"/><circle cx="100" cy="104" r="76" fill="#ffe680" opacity="0.6"/>'
    return glow + tangerine(100, 108, 54, "#ffdb3d", "#f5b21a", "#fffbe0", 6) + sparkle(42, 50, 17) + sparkle(166, 74, 13) + sparkle(150, 160, 15) + sparkle(48, 150, 10)


def seed():
    body = path("M 100 26 C 142 62, 152 112, 100 174 C 48 112, 58 62, 100 26 Z", "#ffd23f", INK, 7)
    body += '<path d="M 100 170 C 146 114, 138 66, 104 36 C 126 74, 126 122, 100 170 Z" fill="#f0a81c" opacity="0.8"/>'
    body += path("M 82 72 C 76 88, 76 104, 82 118", "none", "#fffbe0", 9)
    sprout = path("M 100 32 C 100 14, 86 6, 70 8 C 72 24, 84 32, 100 32 C 116 32, 130 22, 130 4 C 112 4, 100 14, 100 32 Z", LEAF, INK, 6)
    return body + sprout + sparkle(158, 62, 16) + sparkle(36, 136, 12)


def tub():
    """카피바라 앞에 놓는 나무 욕조."""
    body = path("M 14 70 L 30 178 C 60 192, 140 192, 170 178 L 186 70 Z", WOOD_LIGHT)
    planks = path("M 48 74 L 56 184 M 82 76 L 86 188 M 118 76 L 114 188 M 152 74 L 144 184", "none", WOOD_DARK, 4)
    bands = path("M 18 98 C 60 110, 140 110, 182 98", "none", INK, 15) + path("M 18 98 C 60 110, 140 110, 182 98", "none", "#e0a93b", 8)
    bands += path("M 27 156 C 64 168, 136 168, 173 156", "none", INK, 15) + path("M 27 156 C 64 168, 136 168, 173 156", "none", "#e0a93b", 8)
    return body + planks + bands


def cloud(fill="#ffffff", opacity=0.9):
    return f'<path d="M 30 120 A 30 30 0 0 1 46 66 A 42 42 0 0 1 122 50 A 34 34 0 0 1 172 92 A 24 24 0 0 1 160 128 L 40 128 Z" fill="{fill}" opacity="{opacity}"/>'

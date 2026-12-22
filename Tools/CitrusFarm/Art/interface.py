"""버튼, 창, 아이콘처럼 화면에 쓰는 그림을 그리는 함수 모음."""

import math

import shapes as s

CREAM, CREAM_LIGHT = "#fff1d6", "#fffaf0"


def button(color, dark, light):
    # 아래쪽에 두께가 있는 누름 버튼. 128×112, 9조각으로 늘여 쓴다
    return s.rect(4, 8, 120, 100, dark, 30, s.INK, 6) + s.rect(4, 4, 120, 90, color, 30, s.INK, 6) + f'<path d="M 32 15 L 96 15" stroke="{light}" stroke-width="8" stroke-linecap="round" opacity="0.8"/>'


def round_button(color, dark, light):
    return s.ellipse(64, 68, 57, 55, dark, s.INK, 6) + s.ellipse(64, 61, 57, 55, color, s.INK, 6) + f'<path d="M 34 30 A 48 46 0 0 1 72 17" stroke="{light}" stroke-width="8" stroke-linecap="round" fill="none" opacity="0.85"/>'


def panel(fill, border=s.INK, inner=None, radius=30):
    out = s.rect(4, 4, 120, 120, fill, radius, border, 6)
    if inner:
        out += s.rect(12, 12, 104, 104, "none", radius - 8, inner, 4)
    return out


def popup_frame():
    out = s.rect(6, 6, 244, 244, s.WOOD_LIGHT, 46, s.INK, 8) + s.rect(24, 24, 208, 208, CREAM, 32, s.WOOD_DARK, 5)
    for x, y in ((24, 24), (232, 24), (24, 232), (232, 232)):
        out += s.ellipse(x, y, 7, 7, "#e0a93b", s.INK, 3)
    return out


def ribbon():
    # 창 제목 띠. 640×140
    tail = "".join(s.path(d, "#d9581f", s.INK, 6) for d in ("M 6 46 L 90 46 L 90 132 L 6 132 L 36 89 Z", "M 634 46 L 550 46 L 550 132 L 634 132 L 604 89 Z"))
    fold = s.path("M 62 108 L 90 132 L 90 108 Z", "#a83f12", s.INK, 5) + s.path("M 578 108 L 550 132 L 550 108 Z", "#a83f12", s.INK, 5)
    body = s.path("M 62 14 C 200 2, 440 2, 578 14 L 578 108 C 440 96, 200 96, 62 108 Z", "#ff8a3c", s.INK, 6)
    shine = s.path("M 84 26 C 220 16, 420 16, 556 26", "none", "#ffc08f", 6)
    return tail + fold + body + shine


def icon(name):
    # 128×128 아이콘
    white, ink = "#ffffff", s.INK
    if name == "calendar":
        return s.rect(20, 28, 88, 82, white, 12) + s.path("M 20 56 L 20 40 A 12 12 0 0 1 32 28 L 96 28 A 12 12 0 0 1 108 40 L 108 56 Z", "#ff7f50") + s.path("M 42 18 L 42 38 M 86 18 L 86 38", "none", ink, 9) + s.group(s.tangerine(0, 0, 18), 64, 84)
    if name == "roulette":
        colors = ["#ff9f2e", "#fff1d6", "#5fb548", "#fff1d6", "#ff7f50", "#ffd23f"]
        out = ""
        for i, color in enumerate(colors):
            a, b = math.radians(60 * i - 90), math.radians(60 * i - 30)
            out += s.path(f"M 64 68 L {64 + 48 * math.cos(a):.1f} {68 + 48 * math.sin(a):.1f} A 48 48 0 0 1 {64 + 48 * math.cos(b):.1f} {68 + 48 * math.sin(b):.1f} Z", color, ink, 4)
        return s.ellipse(64, 68, 53, 53, "#e0a93b") + out + s.ellipse(64, 68, 11, 11, white, ink, 4) + s.path("M 50 6 L 78 6 L 64 32 Z", "#e03131")
    if name == "notice":
        return s.path("M 22 52 L 52 48 L 100 22 L 100 100 L 52 78 L 22 74 Z", "#ff8a3c") + s.path("M 38 78 L 46 106 L 62 106 L 56 80", "#ffd23f") + s.path("M 112 46 L 122 40 M 114 62 L 126 62 M 112 78 L 122 84", "none", ink, 6) + s.path("M 52 48 L 52 78", "none", ink, 5)
    if name == "trophy":
        return s.path("M 38 34 C 14 32, 16 64, 44 66 M 90 34 C 114 32, 112 64, 84 66", "none", ink, 14) + s.path("M 38 34 C 14 32, 16 64, 44 66 M 90 34 C 114 32, 112 64, 84 66", "none", "#ffd23f", 5) + s.path("M 34 20 L 94 20 C 96 60, 84 78, 64 82 C 44 78, 32 60, 34 20 Z", "#ffd23f") + s.path("M 56 82 L 72 82 L 74 98 L 54 98 Z", "#f0a81c") + s.rect(40, 97, 48, 14, s.WOOD, 5) + s.sparkle(56, 44, 13, white)
    if name == "gear":
        d = ""
        for i in range(8):
            for k, (r, o) in enumerate(((40, -13), (54, -9), (54, 9), (40, 13))):
                a = math.radians(45 * i + o)
                d += f"{'M' if i == 0 and k == 0 else 'L'} {64 + r * math.cos(a):.1f} {64 + r * math.sin(a):.1f} "
        return s.path(d + "Z", "#c3c8d0") + s.ellipse(64, 64, 17, 17, CREAM)
    if name in ("cloud_ok", "cloud_sync", "cloud_off"):
        cloud = "M 32 96 A 24 24 0 0 1 34 50 A 32 32 0 0 1 94 46 A 26 26 0 0 1 98 96 Z"
        if name == "cloud_ok":
            return s.path(cloud, white) + s.path("M 48 70 L 61 83 L 84 58", "none", ink, 15) + s.path("M 48 70 L 61 83 L 84 58", "none", "#5fb548", 8)
        if name == "cloud_sync":
            return s.path(cloud, "#ffe9a8") + "".join(s.ellipse(x, 74, 6, 6, ink, "none", 0) for x in (46, 65, 84))
        return s.path(cloud, "#f2b8b0") + s.path("M 52 60 L 78 86 M 78 60 L 52 86", "none", ink, 15) + s.path("M 52 60 L 78 86 M 78 60 L 52 86", "none", "#e03131", 7)
    if name == "sound":
        return s.path("M 18 48 L 40 48 L 68 24 L 68 104 L 40 80 L 18 80 Z", white) + s.path("M 82 48 C 92 56, 92 72, 82 80 M 96 36 C 114 52, 114 76, 96 92", "none", ink, 8)
    if name == "music":
        return s.path("M 48 92 L 48 28 L 102 18 L 102 80", "none", ink, 12) + s.ellipse(36, 94, 17, 13, "#ff8a3c") + s.ellipse(90, 82, 17, 13, "#ff8a3c")
    if name == "clock":
        return s.ellipse(64, 66, 48, 48, white) + s.path("M 64 66 L 64 36 M 64 66 L 84 78", "none", ink, 8)
    if name == "snow":
        lines = "".join(f'<g transform="rotate({60 * i} 64 64)">' + s.path("M 64 64 L 64 16 M 64 30 L 52 20 M 64 30 L 76 20", "none", color, w) + "</g>" for color, w in ((ink, 15), ("#9fd8ff", 7)) for i in range(6))
        return lines
    if name == "hand":
        return s.path("M 44 112 C 26 92, 18 78, 24 70 C 30 64, 38 70, 46 80 L 46 26 A 9 9 0 0 1 64 26 L 64 56 A 9 8 0 0 1 80 58 A 9 8 0 0 1 95 62 A 9 8 0 0 1 108 68 L 108 88 C 106 102, 98 108, 96 116 Z", "#fff1d6") + s.sparkle(90, 28, 16, "#ffd23f", ink, 3)
    if name == "check":
        return s.path("M 24 66 L 52 94 L 106 34", "none", ink, 30) + s.path("M 24 66 L 52 94 L 106 34", "none", "#5fb548", 17)
    if name == "lock":
        return s.path("M 42 58 L 42 42 A 22 22 0 0 1 86 42 L 86 58", "none", ink, 18) + s.path("M 42 58 L 42 42 A 22 22 0 0 1 86 42 L 86 58", "none", "#c3c8d0", 8) + s.rect(28, 56, 72, 54, "#ffd23f", 12) + s.ellipse(64, 78, 8, 8, ink, "none", 0) + s.path("M 64 82 L 64 94", "none", ink, 7)
    if name == "close":
        return s.path("M 38 38 L 90 90 M 90 38 L 38 90", "none", ink, 28) + s.path("M 38 38 L 90 90 M 90 38 L 38 90", "none", white, 15)
    if name == "flag":
        return s.path("M 32 14 L 32 116", "none", ink, 13) + s.path("M 36 20 C 60 8, 74 34, 106 20 L 106 70 C 78 84, 62 58, 36 70 Z", "#ff8a3c") + s.group(s.tangerine(0, 0, 14), 70, 47)
    if name == "logout":
        return s.rect(22, 18, 54, 92, s.WOOD_LIGHT, 8) + s.path("M 62 64 L 112 64 M 94 44 L 114 64 L 94 84", "none", ink, 17) + s.path("M 62 64 L 112 64 M 94 44 L 114 64 L 94 84", "none", white, 8)
    if name == "storm":
        return s.sparkle(64, 64, 58, "#ffd23f", ink, 5) + s.group(s.tangerine(0, 0, 20, "#ffdb3d", "#f5b21a", "#fffbe0"), 64, 66)
    raise KeyError(name)


ICONS = ["calendar", "roulette", "notice", "trophy", "gear", "cloud_ok", "cloud_sync", "cloud_off", "sound", "music", "clock", "snow", "hand", "check", "lock", "close", "flag", "logout", "storm"]


def wheel():
    # 640×640 룰렛 판. 0번 칸의 가운데가 위를 향한다
    colors = ["#ff9f2e", "#fff1d6", "#8ccf63", "#ffd23f", "#fff1d6", "#ff7f50"]
    out = s.ellipse(320, 320, 312, 312, "#d9822b", s.INK, 8) + s.ellipse(320, 320, 282, 282, "#fff", s.INK, 6)
    for i, color in enumerate(colors):
        a, b = math.radians(60 * i - 120), math.radians(60 * i - 60)
        out += s.path(f"M 320 320 L {320 + 280 * math.cos(a):.1f} {320 + 280 * math.sin(a):.1f} A 280 280 0 0 1 {320 + 280 * math.cos(b):.1f} {320 + 280 * math.sin(b):.1f} Z", color, s.INK, 5)
    for i in range(18):
        a = math.radians(20 * i)
        out += s.ellipse(round(320 + 297 * math.cos(a), 1), round(320 + 297 * math.sin(a), 1), 8, 8, "#fff6c9" if i % 2 else "#ffd23f", s.INK, 3)
    return out + s.ellipse(320, 320, 52, 52, "#e0a93b", s.INK, 6) + s.group(s.tangerine(0, 0, 32), 320, 322)


def pin():
    return s.path("M 14 10 L 106 10 C 112 40, 84 82, 60 126 C 36 82, 8 40, 14 10 Z", "#e03131", s.INK, 7) + s.ellipse(60, 40, 15, 15, "#ffd23f", s.INK, 4)


def logo():
    # 1100×420 제목
    def word(text, x, y, size, fill):
        common = f'x="{x}" y="{y}" font-size="{size}" text-anchor="middle"'
        return (
            f'<text {common} stroke="{s.INK}" stroke-width="40" stroke-linejoin="round" fill="{s.INK}" dy="9">{text}</text>'
            f'<text {common} stroke="#fffaf0" stroke-width="20" stroke-linejoin="round" fill="#fffaf0">{text}</text>'
            f'<text {common} fill="{fill}">{text}</text>'
        )

    gradient = '<defs><linearGradient id="gold" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#ffb52e"/><stop offset="1" stop-color="#f0641e"/></linearGradient></defs>'
    fruits = s.tangerine(120, 285, 62) + s.group(s.tangerine(0, 0, 46), 990, 300, 1, 14) + s.group(s.tangerine(0, 0, 34), 1050, 200, 1, -10)
    return gradient + fruits + word("카피바라", 550, 150, 118, "#8f5528") + word("귤 왕국", 550, 340, 190, "url(#gold)") + s.sparkle(236, 90, 30, "#ffd23f", s.INK, 5) + s.sparkle(880, 70, 24, "#ffd23f", s.INK, 5)


def glow():
    return '<defs><radialGradient id="glow"><stop offset="0" stop-color="#fff" stop-opacity="1"/><stop offset="0.4" stop-color="#fff" stop-opacity="0.45"/><stop offset="1" stop-color="#fff" stop-opacity="0"/></radialGradient></defs><circle cx="128" cy="128" r="128" fill="url(#glow)"/>'


def rays():
    out = ""
    for i in range(12):
        a, b = math.radians(30 * i), math.radians(30 * i + 13)
        out += f'<path d="M 256 256 L {256 + 256 * math.cos(a):.0f} {256 + 256 * math.sin(a):.0f} L {256 + 256 * math.cos(b):.0f} {256 + 256 * math.sin(b):.0f} Z" fill="#fff"/>'
    return '<defs><radialGradient id="fade"><stop offset="0" stop-color="#fff"/><stop offset="1" stop-color="#000"/></radialGradient><mask id="m"><circle cx="256" cy="256" r="256" fill="url(#fade)"/></mask></defs><g mask="url(#m)">' + out + "</g>"

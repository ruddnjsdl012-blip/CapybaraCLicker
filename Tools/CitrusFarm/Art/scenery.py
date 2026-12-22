"""배경 네 가지와 이야기 그림을 그리는 함수 모음."""

import base64
import io
import random

from PIL import Image

import shapes as s

THEMES = {
    "withered": dict(sky=("#e9d9b8", "#f6ecd4"), sun="#fff4d6", hill=("#cdb98c", "#bda675"), bush=("#b39b62", "#a58d57"), ground=("#d9bf87", "#c9ab6e"), row="#b8965a", path="#e6d2a4", cloud="#fbf3df"),
    "green": dict(sky=("#79cdf0", "#d5f3f7"), sun="#fff7c9", hill=("#8fd2b2", "#6dbf93"), bush=("#58ad5c", "#479a52"), ground=("#a6da6c", "#84c455"), row="#6eab45", path="#f3dca6", cloud="#ffffff"),
    "winter": dict(sky=("#8ea9cf", "#dfe9f5"), sun="#f3f7ff", hill=("#b9cbe2", "#a5bbd8"), bush=("#dfe9f4", "#c8d8ea"), ground=("#f1f6fc", "#d8e4f1"), row="#bccde0", path="#e3ebf5", cloud="#eef3fa"),
    "golden": dict(sky=("#ffb25e", "#ffe9b0"), sun="#fffbe0", hill=("#f2b56b", "#e39c55"), bush=("#c9a03c", "#a98a35"), ground=("#e6d163", "#ccb347"), row="#b4973a", path="#ffe7b0", cloud="#fff3d9"),
}


def hills(points, color):
    d = f"M -20 1100 L -20 {points[0][1]} "
    for (x0, y0), (x1, y1) in zip(points, points[1:]):
        mid = (x0 + x1) / 2
        d += f"C {mid} {y0}, {mid} {y1}, {x1} {y1} "
    return f'<path d="{d} L 1960 1100 Z" fill="{color}"/>'


def background(name):
    t = THEMES[name]
    rng = random.Random(5)
    out = (
        f'<defs><linearGradient id="sky-{name}" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="{t["sky"][0]}"/><stop offset="1" stop-color="{t["sky"][1]}"/></linearGradient>'
        f'<linearGradient id="ground-{name}" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="{t["ground"][0]}"/><stop offset="1" stop-color="{t["ground"][1]}"/></linearGradient>'
        f'<radialGradient id="sun-{name}"><stop offset="0" stop-color="{t["sun"]}"/><stop offset="0.35" stop-color="{t["sun"]}" stop-opacity="0.9"/><stop offset="1" stop-color="{t["sun"]}" stop-opacity="0"/></radialGradient></defs>'
        f'<rect width="1920" height="1080" fill="url(#sky-{name})"/>'
        f'<circle cx="300" cy="170" r="300" fill="url(#sun-{name})"/>'
    )
    for x, y, k in ((60, 90, 1.3), (520, 40, 1.0), (880, 120, 1.5), (1380, 50, 1.2), (1700, 150, 1.4)):
        out += s.group(s.cloud(t["cloud"], 0.75), x, y, k)
    out += hills([(-20, 420), (260, 330), (620, 430), (980, 320), (1380, 420), (1720, 310), (1940, 400)], t["hill"][0])
    out += hills([(-20, 470), (380, 420), (760, 480), (1180, 400), (1560, 480), (1940, 420)], t["hill"][1])
    for i in range(34):
        x = -30 + i * 60 + rng.uniform(-14, 14)
        r = rng.uniform(38, 64)
        color = t["bush"][i % 2]
        out += f'<ellipse cx="{x:.0f}" cy="{506 - r * 0.25:.0f}" rx="{r:.0f}" ry="{r * 0.95:.0f}" fill="{color}"/>'
    out += f'<path d="M -20 505 C 480 480, 1300 488, 1940 508 L 1940 1100 L -20 1100 Z" fill="url(#ground-{name})"/>'
    # 밭고랑: 멀리서 가까이 올수록 넓어진다
    for i in range(7):
        y = 560 + i * i * 11 + i * 14
        out += f'<path d="M -20 {y} C 500 {y - 22}, 1300 {y - 18}, 1940 {y + 4}" fill="none" stroke="{t["row"]}" stroke-width="{5 + i * 1.6:.1f}" opacity="0.28" stroke-linecap="round"/>'
    # 욕조로 이어지는 흙길
    out += f'<path d="M 620 1100 C 700 930, 640 830, 780 740 C 900 665, 1040 640, 1010 505 L 1050 505 C 1100 660, 1010 720, 900 800 C 800 872, 860 960, 850 1100 Z" fill="{t["path"]}" opacity="0.85"/>'
    out += f'<ellipse cx="330" cy="900" rx="330" ry="86" fill="{t["path"]}" opacity="0.8"/>'
    for _ in range(46):
        x, y = rng.uniform(0, 1920), rng.uniform(560, 1060)
        k = 0.5 + (y - 500) / 700
        if name == "green":
            c = rng.choice(["#fff", "#ffe066", "#ffb3c1"])
            out += "".join(f'<circle cx="{x + dx * k * 5:.0f}" cy="{y + dy * k * 5:.0f}" r="{4 * k:.1f}" fill="{c}"/>' for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1))) + f'<circle cx="{x:.0f}" cy="{y:.0f}" r="{3 * k:.1f}" fill="#f59f00"/>'
        elif name == "golden":
            out += s.sparkle(x, y, 11 * k, "#fff8d0")
        elif name == "withered":
            out += f'<path d="M {x:.0f} {y:.0f} l {18 * k:.0f} {-7 * k:.0f} M {x:.0f} {y:.0f} l {12 * k:.0f} {9 * k:.0f} M {x:.0f} {y:.0f} l {-14 * k:.0f} {-3 * k:.0f}" stroke="#a78550" stroke-width="{2.6 * k:.1f}" stroke-linecap="round" opacity="0.6"/>'
        else:
            out += f'<ellipse cx="{x:.0f}" cy="{y:.0f}" rx="{26 * k:.0f}" ry="{8 * k:.0f}" fill="#ffffff" opacity="0.8"/>'
    # 뒤쪽 울타리
    posts = "".join(f'<rect x="{x}" y="474" width="13" height="48" rx="5" fill="{s.WOOD_LIGHT}" stroke="{s.INK}" stroke-width="3"/>' for x in range(20, 1920, 92))
    out += f'<rect x="-20" y="484" width="1960" height="9" fill="{s.WOOD_LIGHT}" stroke="{s.INK}" stroke-width="3"/><rect x="-20" y="503" width="1960" height="9" fill="{s.WOOD_LIGHT}" stroke="{s.INK}" stroke-width="3"/>' + posts
    return out


def capybara_image(sheet_path):
    """기존 카피바라 그림의 첫 장면을 잘라 SVG 안에 넣는다."""
    frame = Image.open(sheet_path).convert("RGBA").crop((0, 0, 340, 340))
    buffer = io.BytesIO()
    frame.save(buffer, "PNG")
    data = base64.b64encode(buffer.getvalue()).decode()
    return f'<image href="data:image/png;base64,{data}" x="0" y="0" width="340" height="340"/>'


def crown():
    return s.path("M 4 60 L 0 14 L 26 36 L 45 2 L 64 36 L 90 14 L 86 60 Z", "#ffd23f") + s.ellipse(45, 46, 7, 7, "#ff7f50", s.INK, 3)


def bather(capybara, x, y, scale, with_crown=False):
    """나무 욕조에 들어간 카피바라. (x, y)는 욕조 바닥의 가운데."""
    top = s.group(crown(), 178, 4, 0.85, -4) if with_crown else s.group(s.tangerine(0, 0, 26), 214, 44)
    body = s.group(capybara, -170, -370) + s.group(top, -170, -370) + s.group(s.tub(), -190, -230, 1.9, 0)
    return s.shadow(x, y + 118 * scale, 190 * scale) + s.group(body, x, y, scale)


def snow(count, seed, width=1120, height=560):
    rng = random.Random(seed)
    return "".join(f'<circle cx="{rng.uniform(0, width):.0f}" cy="{rng.uniform(0, height):.0f}" r="{rng.uniform(3, 9):.1f}" fill="#fff" opacity="{rng.uniform(0.6, 1):.2f}"/>' for _ in range(count))


def confetti(count, seed, width=1120, height=560):
    rng = random.Random(seed)
    colors = ["#ff7f50", "#ffd23f", "#5fb548", "#ffffff", "#ffb3c1", "#7fdccf"]
    return "".join(f'<rect x="{rng.uniform(0, width):.0f}" y="{rng.uniform(0, height * 0.8):.0f}" width="13" height="8" rx="2" fill="{rng.choice(colors)}" transform="rotate({rng.uniform(0, 180):.0f} {rng.uniform(0, width):.0f} {rng.uniform(0, height):.0f})"/>' for _ in range(count))


def stories(capybara):
    """이야기 그림 다섯 장. 크기는 모두 1120×560이다."""
    def scene(theme, content):
        return s.group(background(theme), -40, -120, 0.68) + content

    return {
        "story_1_withered": scene("withered", s.group(s.tree(withered=True), 640, 100, 2.1) + bather(capybara, 330, 400, 0.82)),
        "story_2_green": scene("green", s.group(s.tree(8), 60, 130, 1.25) + s.group(s.tree(6), 900, 150, 1.1) + s.group(s.juicer(), 640, 170, 1.5) + s.group(s.duck(), 560, 390, 0.75) + s.group(s.duck(), 880, 400, 0.7) + bather(capybara, 380, 415, 0.72)),
        "story_3_winter": scene("winter", s.group(s.greenhouse(), 700, 180, 1.55) + s.group(s.airship(), 730, 10, 0.95) + bather(capybara, 360, 405, 0.82) + snow(150, 3) + f'<rect width="1120" height="560" fill="#6f8fc4" opacity="0.16"/>'),
        "story_4_worldtree": scene("golden", '<circle cx="640" cy="230" r="300" fill="#fff8d0" opacity="0.55"/>' + s.group(s.worldtree(), 380, -6, 2.65) + bather(capybara, 215, 445, 0.55) + s.group(s.duck(), 900, 390, 0.75)),
        "story_5_kingdom": scene("golden", '<circle cx="560" cy="210" r="330" fill="#fff8d0" opacity="0.6"/>' + s.group(s.worldtree(), 350, -50, 2.1) + s.group(s.greenhouse(), 20, 210, 0.95) + s.group(s.juicer(), 200, 250, 0.9) + s.group(s.spa(), 760, 260, 0.9) + s.group(s.train(), 900, 220, 1.0) + s.group(s.airship(), 880, 10, 0.85) + s.group(s.airship(), 60, 0, 0.7) + bather(capybara, 560, 440, 0.62, True) + s.group(s.duck(), 330, 420, 0.6) + s.group(s.duck(), 700, 425, 0.6) + confetti(110, 9)),
    }

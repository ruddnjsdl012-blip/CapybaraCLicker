"""귤 왕국의 그림을 모두 그려 Assets/03_Sprite/CitrusFarm에 저장한다.

실행: python Tools/CitrusFarm/Art/build_art.py (Pillow와 Chrome이 필요하다)
"""

import sys
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))

import interface as ui  # noqa: E402
import scenery  # noqa: E402
import shapes as s  # noqa: E402
from render import render_sheet  # noqa: E402

ROOT = Path(__file__).resolve().parents[3]
OUTPUT = ROOT / "Assets" / "03_Sprite" / "CitrusFarm"
FONT = ROOT / "Assets" / "06_Font" / "ONE-Mobile-POP.otf"
SHEET = ROOT / "Assets" / "03_Sprite" / "Ingame" / "Ingame_capybara_idle_spritesheet.png"


def square(name, content, size=384):
    # 외곽선이 잘리지 않게 사방에 여백을 둔다
    return (name, size, size, "-10 -10 220 220", content)


def main():
    buildings = [square(f"building_{name}", draw()) for name, draw in (
        ("duck", s.duck), ("tree", lambda: s.tree(8)), ("greenhouse", s.greenhouse), ("juicer", s.juicer),
        ("spa", s.spa), ("train", s.train), ("airship", s.airship), ("worldtree", s.worldtree))]
    ingame = buildings + [
        square("tree_withered", s.tree(withered=True)), square("golden_yuzu", s.yuzu(), 320),
        square("tub", s.tub(), 512), ("cloud", 256, 200, "0 20 200 140", s.cloud()),
        ("particle_leaf", 64, 64, "-6 -20 40 40", s.path("M 0 0 C 6 -14, 20 -14, 26 -4 C 18 6, 8 6, 0 0 Z", s.LEAF, s.INK, 3)),
        ("particle_tangerine", 96, 96, "0 0 96 96", s.tangerine(46, 54, 34)),
        ("particle_drop", 64, 64, "0 0 64 64", s.path("M 32 6 C 46 26, 52 34, 52 42 A 20 18 0 0 1 12 42 C 12 34, 18 26, 32 6 Z", "#ffb52e", s.INK, 4)),
        ("particle_snow", 64, 64, "0 0 64 64", s.ellipse(32, 32, 26, 26, "#ffffff", "#c4d8f0", 5)),
        ("particle_sparkle", 64, 64, "0 0 64 64", s.sparkle(32, 32, 30, "#ffffff")),
        ("crown", 160, 128, "-10 -8 110 88", scenery.crown()), ("particle_confetti", 32, 32, "0 0 32 32", '<rect x="4" y="9" width="24" height="14" rx="3" fill="#fff"/>'),
        ("glow", 256, 256, "0 0 256 256", ui.glow()), ("rays", 512, 512, "0 0 512 512", ui.rays()),
    ]
    screen = [
        ("button_orange", 128, 112, "0 0 128 112", ui.button("#ff9f2e", "#d9701a", "#ffd39a")),
        ("button_green", 128, 112, "0 0 128 112", ui.button("#79c952", "#4c9a35", "#c1eca0")),
        ("button_gray", 128, 112, "0 0 128 112", ui.button("#cfc6b8", "#a3988a", "#ece6db")),
        ("button_red", 128, 112, "0 0 128 112", ui.button("#ff7f6b", "#cf4a3a", "#ffc3b8")),
        ("round_cream", 128, 128, "0 0 128 128", ui.round_button("#fff1d6", "#e0b878", "#ffffff")),
        ("round_red", 128, 128, "0 0 128 128", ui.round_button("#ff7f6b", "#cf4a3a", "#ffc3b8")),
        ("panel_cream", 128, 128, "0 0 128 128", ui.panel(ui.CREAM, inner="#f0cf9a")),
        ("panel_card", 128, 128, "0 0 128 128", ui.panel(ui.CREAM_LIGHT)),
        ("panel_card_off", 128, 128, "0 0 128 128", ui.panel("#e6dccb", "#8d7a68")),
        ("panel_gold", 128, 128, "0 0 128 128", ui.panel("#ffe08a", inner="#fff6c9")),
        ("panel_green", 128, 128, "0 0 128 128", ui.panel("#cdeeb2", inner="#ecfadf")),
        ("panel_wood", 128, 128, "0 0 128 128", ui.panel(s.WOOD_LIGHT, inner="#edbd85")),
        ("panel_dark", 128, 128, "0 0 128 128", '<rect x="0" y="0" width="128" height="128" rx="34" fill="#3a2316" opacity="0.72"/>'),
        ("panel_icon", 128, 128, "0 0 128 128", ui.panel("#d9f0ff", inner="#ffffff", radius=26)),
        ("panel_white", 64, 64, "0 0 64 64", '<rect width="64" height="64" rx="20" fill="#fff"/>'),
        ("popup_frame", 256, 256, "0 0 256 256", ui.popup_frame()),
        ("ribbon", 640, 140, "0 0 640 140", ui.ribbon()),
        ("reddot", 64, 64, "0 0 64 64", s.ellipse(32, 32, 24, 24, "#f03e3e", "#fff", 6)),
        ("wheel", 640, 640, "0 0 640 640", ui.wheel()), ("wheel_pin", 120, 136, "0 0 120 136", ui.pin()),
        ("logo", 1100, 420, "0 0 1100 420", ui.logo()),
        square("icon_tangerine", s.tangerine(100, 112, 78), 256), square("icon_seed", s.seed(), 256),
    ] + [(f"icon_{name}", 128, 128, "0 0 128 128", ui.icon(name)) for name in ui.ICONS]
    backgrounds = [(f"background_{name}", 1920, 1080, "0 0 1920 1080", scenery.background(name)) for name in scenery.THEMES]
    capybara = scenery.capybara_image(SHEET)
    stories = [(name, 1120, 560, "0 0 1120 560", content) for name, content in scenery.stories(capybara).items()]

    # 서로 관계없는 네 묶음을 동시에 찍는다
    with ThreadPoolExecutor(4) as pool:
        jobs = [
            pool.submit(render_sheet, ingame, OUTPUT / "Ingame"),
            pool.submit(render_sheet, screen, OUTPUT / "UI", FONT),
            pool.submit(render_sheet, backgrounds, OUTPUT / "Background"),
            pool.submit(render_sheet, stories, OUTPUT / "Story"),
        ]
        print(sum(len(job.result()) for job in jobs), "장 저장")


if __name__ == "__main__":
    main()

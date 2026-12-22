"""SVG 조각을 큰 종이 한 장에 늘어놓고 Chrome으로 찍은 뒤 하나씩 잘라 PNG로 저장하는 도구."""

import subprocess
import tempfile
from pathlib import Path

from PIL import Image

CHROME = r"C:\Program Files\Google\Chrome\Application\chrome.exe"
Image.MAX_IMAGE_PIXELS = None


def screenshot(html, width, height, output):
    with tempfile.TemporaryDirectory() as folder:
        page = Path(folder) / "page.html"
        page.write_text(html, encoding="utf-8")
        subprocess.run(
            [
                CHROME, "--headless=new", "--disable-gpu", "--hide-scrollbars", "--force-device-scale-factor=1",
                "--default-background-color=00000000", f"--user-data-dir={folder}/profile",
                f"--window-size={width},{height}", f"--screenshot={output}", page.as_uri(),
            ],
            check=True, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL, timeout=60,
        )


def render_sheet(items, folder, font=None, sheet_width=4096):
    """items: (이름, 너비, 높이, viewBox, SVG 내용). 줄을 바꿔 가며 놓고 한 번에 찍는다."""
    x = y = row_height = 0
    placed, body = [], []
    for name, width, height, view_box, content in items:
        if x + width > sheet_width:
            x, y, row_height = 0, y + row_height + 4, 0
        body.append(
            f'<svg xmlns="http://www.w3.org/2000/svg" style="position:absolute;left:{x}px;top:{y}px" '
            f'width="{width}" height="{height}" viewBox="{view_box}">{content}</svg>'
        )
        placed.append((name, x, y, width, height))
        x, row_height = x + width + 4, max(row_height, height)
    total = y + row_height
    face = f"@font-face{{font-family:Game;src:url('{Path(font).resolve().as_uri()}')}}" if font else ""
    html = f"<html><head><meta charset='utf-8'><style>{face} body{{margin:0;background:transparent}} text{{font-family:Game}}</style></head><body>{''.join(body)}</body></html>"
    folder = Path(folder)
    folder.mkdir(parents=True, exist_ok=True)
    with tempfile.TemporaryDirectory() as temporary:
        output = Path(temporary) / "sheet.png"
        screenshot(html, sheet_width, total, output)
        sheet = Image.open(output).convert("RGBA")
        for name, left, top, width, height in placed:
            sheet.crop((left, top, left + width, top + height)).save(folder / f"{name}.png", optimize=True)
    return [name for name, *_ in placed]

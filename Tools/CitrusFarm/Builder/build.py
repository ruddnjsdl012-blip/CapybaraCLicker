"""열려 있는 Unity Editor에서 귤 왕국의 에셋, 프리팹, 씬을 만든다.

실행: python Tools/CitrusFarm/Builder/build.py [assets] [prefabs] [scenes]   (비우면 셋 다)
서버 저장소가 옆에 없으면 --server로 위치를 알려 준다. 기획 데이터의 글자를 글꼴에 굽는 데 쓴다.
"""

import argparse
import os
import re
import subprocess
import sys
import tempfile
from pathlib import Path

HERE = Path(__file__).resolve().parent
PROJECT = HERE.parents[2]
STEPS = {"assets": ("ImportAssets.cs",), "prefabs": ("Kit.cs", "BuildPrefabs.cs"), "scenes": ("Kit.cs", "BuildScenes.cs")}


def collect_characters(server):
    # 코드, 이야기, 서버의 기획 값과 안내 글에 나오는 글자를 모두 모은다
    files = [*(PROJECT / "Assets/01_Script/CitrusFarm").rglob("*.cs"), *HERE.glob("*.cs")]
    if server.exists():
        files += [*(server / "src/citrus").rglob("*.json"), *(server / "src/citrus").rglob("*.py")]
    text = "".join(re.sub(r"^\s*(//|#).*$", "", file.read_text(encoding="utf-8"), flags=re.M) for file in files)
    basic = "".join(chr(code) for code in range(32, 127)) + "만억조경해자양구간정재극∞×→·…“”‘’「」"
    characters = "".join(sorted({c for c in text + basic if c.isprintable() and ord(c) < 0x10000}))
    (HERE / "characters.txt").write_text(characters, encoding="utf-8")
    print(f"글꼴에 구울 글자 {len(characters)}개")


def run(step):
    # 여러 파일을 하나로 이어 열려 있는 에디터에서 실행한다
    source = "\n".join((HERE / name).read_text(encoding="utf-8") for name in STEPS[step])
    entry = {"assets": "ImportAssets", "prefabs": "BuildPrefabs", "scenes": "BuildScenes"}[step]
    with tempfile.TemporaryDirectory() as folder:
        file = Path(folder) / f"{entry}.cs"
        file.write_text(source, encoding="utf-8")
        command = f'unity command script run --file "{file}" --entry CitrusFarm.Builder.{entry}.Run --timeout 300'
        result = subprocess.run(command, shell=True, cwd=PROJECT, env={**os.environ, "UNITY_NO_AGENT_HINTS": "1"}, capture_output=True, encoding="utf-8", errors="replace")
    print(result.stdout.strip(), result.stderr.strip())
    return result.returncode


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("steps", nargs="*", help="assets, prefabs, scenes")
    parser.add_argument("--server", type=Path, default=Path.home() / "PycharmProjects/capybara-server")
    arguments = parser.parse_args()
    steps = arguments.steps or list(STEPS)
    if "assets" in steps:
        collect_characters(arguments.server)
    for step in steps:
        if code := run(step):
            sys.exit(code)


if __name__ == "__main__":
    main()

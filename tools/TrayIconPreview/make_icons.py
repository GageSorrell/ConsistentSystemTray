"""Render removable-media.svg into theme-specific multi-size .ico files.

Each size is rendered from the SVG directly (not downscaled) and stored as a
PNG entry. Colors match the Windows 11 tray glyphs: black at 0.894 alpha on a
light taskbar, white on a dark one.
Usage: python make_icons.py <svg> <out_dir>   (needs: pip install resvg-py)
"""
import struct
import sys
from pathlib import Path

import resvg_py

SIZES = [16, 20, 24, 28, 32, 40, 48, 64]
THEMES = {"light": "rgba(0,0,0,0.894)", "dark": "#ffffff"}


def write_ico(path: Path, pngs: list[tuple[int, bytes]]) -> None:
    header = struct.pack("<HHH", 0, 1, len(pngs))
    offset = 6 + 16 * len(pngs)
    entries, blobs = b"", b""
    for size, data in pngs:
        dim = 0 if size >= 256 else size
        entries += struct.pack("<BBBBHHII", dim, dim, 0, 0, 1, 32, len(data), offset)
        blobs += data
        offset += len(data)
    path.write_bytes(header + entries + blobs)


def main() -> None:
    svg = Path(sys.argv[1]).read_text(encoding="utf-8")
    out = Path(sys.argv[2])
    for theme, color in THEMES.items():
        themed = svg.replace("currentColor", color)
        pngs = [(s, bytes(resvg_py.svg_to_bytes(svg_string=themed, width=s, height=s))) for s in SIZES]
        write_ico(out / f"removable-media-{theme}.ico", pngs)


if __name__ == "__main__":
    main()

# -*- coding: utf-8 -*-
"""生成「条码二维码工具」应用图标 app.ico（多尺寸）。"""
import random
from PIL import Image, ImageDraw

SIZE = 1024
MODULES = 21           # QR 版本 1 的模块数
QUIET = 2              # 静区模块数
TOTAL = MODULES + QUIET * 2
OUTER_PAD = 118                    # 卡片描边 + 内边距
MOD = (SIZE - OUTER_PAD * 2) // TOTAL   # 每个模块的像素
MARGIN = (SIZE - MOD * TOTAL) // 2

BG = (255, 255, 255, 255)
DARK = (21, 101, 192, 255)         # 主色 #1565C0
ACCENT = (0, 150, 136, 255)        # 强调色 #009688


def build_grid():
    """构造一个确定性的、看起来像真二维码的模块矩阵。"""
    rnd = random.Random(20260926)
    grid = [[False] * MODULES for _ in range(MODULES)]

    # 定位图案（三个角）
    def finder(r0, c0):
        for r in range(7):
            for c in range(7):
                edge = r in (0, 6) or c in (0, 6)
                core = 2 <= r <= 4 and 2 <= c <= 4
                grid[r0 + r][c0 + c] = edge or core

    def reserved(r, c):
        for r0, c0 in ((0, 0), (0, MODULES - 7), (MODULES - 7, 0)):
            if r0 - 1 <= r <= r0 + 7 and c0 - 1 <= c <= c0 + 7:
                return True
        if r == 6 or c == 6:          # 定时图案
            return True
        return False

    finder(0, 0)
    finder(0, MODULES - 7)
    finder(MODULES - 7, 0)

    for r in range(MODULES):
        for c in range(MODULES):
            if reserved(r, c):
                continue
            if r == 6:
                grid[r][c] = (c % 2 == 0)
            elif c == 6:
                grid[r][c] = (r % 2 == 0)
            else:
                grid[r][c] = rnd.random() < 0.48
    return grid


def rounded_mask(size, radius):
    mask = Image.new("L", (size, size), 0)
    ImageDraw.Draw(mask).rounded_rectangle([0, 0, size - 1, size - 1], radius=radius, fill=255)
    return mask


def render():
    base = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    draw = ImageDraw.Draw(base)

    # 背景卡片（带一圈主色描边）
    draw.rounded_rectangle([0, 0, SIZE - 1, SIZE - 1], radius=190, fill=BG,
                           outline=DARK, width=26)

    grid = build_grid()
    for r in range(MODULES):
        for c in range(MODULES):
            if not grid[r][c]:
                continue
            # 左上定位图案中心用强调色点缀
            color = ACCENT if (2 <= r <= 4 and 2 <= c <= 4) else DARK
            x0 = MARGIN + c * MOD
            y0 = MARGIN + r * MOD
            draw.rectangle([x0, y0, x0 + MOD - 1, y0 + MOD - 1], fill=color)

    return base


def main():
    img = render()
    sizes = [(16, 16), (24, 24), (32, 32), (48, 48), (64, 64), (128, 128), (256, 256)]
    out = r"D:\harness\条码二维码生成器\MyBarcodeTool\app.ico"
    img.save(out, format="ICO", sizes=sizes)
    # 同时留一份 PNG 便于查看
    img.resize((256, 256), Image.LANCZOS).save(
        r"D:\harness\条码二维码生成器\tools\app_preview.png")
    print("written:", out)


if __name__ == "__main__":
    main()

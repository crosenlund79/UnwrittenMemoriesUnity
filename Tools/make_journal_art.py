"""Claire's notebook: the worn paper and the small pencil sketches in it. Original, drawn here by code; nothing traced.
usage: python make_journal_art.py   -> Assets/Resources/Journal/*.png (graphite on transparent; paper is opaque)"""
import os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__))); OUT = os.path.join(ROOT, 'Assets', 'Resources', 'Journal'); os.makedirs(OUT, exist_ok=True)
S = 2  # supersampling

class Sketch:
    def __init__(s, w=520, h=380, seed=1):
        s.w, s.h = w, h; s.a = np.zeros((h * S, w * S), np.float32); s.r = random.Random(seed)
    def _seg(s, p, q, wgt):
        img = Image.new('L', (s.w * S, s.h * S)); d = ImageDraw.Draw(img); d.line([(p[0] * S, p[1] * S), (q[0] * S, q[1] * S)], fill=int(255 * wgt), width=max(1, int(1.6 * S))); s.a = np.maximum(s.a, np.asarray(img, np.float32) / 255 * (.55 + .45 * s.r.random()))
    def line(s, p, q, wgt=.8, passes=2, wob=1.6):
        for k in range(passes):
            n = max(2, int(math.dist(p, q) / 14)); pts = []
            for i in range(n + 1):
                t = i / n; ex = (s.r.random() - .5) * 6 if i in (0, n) else 0
                pts.append((p[0] + (q[0] - p[0]) * t + (s.r.random() - .5) * wob + ex, p[1] + (q[1] - p[1]) * t + (s.r.random() - .5) * wob + ex))
            for i in range(n): s._seg(pts[i], pts[i + 1], wgt * (.65 + .35 * s.r.random()))
    def poly(s, pts, wgt=.8, closed=True):
        for i in range(len(pts) - (0 if closed else 1)): s.line(pts[i], pts[(i + 1) % len(pts)], wgt)
    def ellipse(s, c, rx, ry, wgt=.8, a0=0, a1=360, passes=2):
        for k in range(passes):
            n = 36; o = s.r.random() * .2; pts = [(c[0] + math.cos(math.radians(a0 + (a1 - a0) * i / n) + o) * rx * (1 + (s.r.random() - .5) * .05), c[1] + math.sin(math.radians(a0 + (a1 - a0) * i / n) + o) * ry * (1 + (s.r.random() - .5) * .05)) for i in range(n + 1)]
            for i in range(n): s._seg(pts[i], pts[i + 1], wgt * (.6 + .4 * s.r.random()))
    def hatch(s, box, ang=55, gap=7, wgt=.45):
        x0, y0, x1, y1 = box; d = (x1 - x0) + (y1 - y0); c, sn = math.cos(math.radians(ang)), math.sin(math.radians(ang))
        for k in np.arange(-d, d, gap):
            p = (x0 + (x1 - x0) / 2 + k * sn - c * d, y0 + (y1 - y0) / 2 - k * c - sn * d); q = (p[0] + 2 * c * d, p[1] + 2 * sn * d)
            a, b = clip(p, q, box)
            if a: s.line(a, b, wgt * (.7 + .3 * s.r.random()), 1, .8)
    def smudge(s, box, k=.35):
        x0, y0, x1, y1 = [int(v * S) for v in box]; n = np.random.default_rng(s.r.randint(0, 999)).random((y1 - y0, x1 - x0)).astype(np.float32)
        img = Image.fromarray((n * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(6 * S)); m = np.asarray(img, np.float32) / 255
        yy, xx = np.mgrid[0:y1 - y0, 0:x1 - x0]; e = np.clip(1 - np.hypot((xx / (x1 - x0) - .5) * 2, (yy / (y1 - y0) - .5) * 2), 0, 1) ** .8
        s.a[y0:y1, x0:x1] = np.maximum(s.a[y0:y1, x0:x1], (m * .5 + .5) * e * k)
    def save(s, name):
        a = Image.fromarray((np.clip(s.a, 0, 1) * 255).astype(np.uint8)).resize((s.w, s.h), Image.LANCZOS)
        g = Image.new('RGBA', (s.w, s.h), (52, 50, 48, 0)); g.putalpha(a); g.save(os.path.join(OUT, f'sketch_{name}.png'))

def clip(p, q, box):
    x0, y0, x1, y1 = box; t0, t1 = 0, 1; dx, dy = q[0] - p[0], q[1] - p[1]
    for pp, qq in ((-dx, p[0] - x0), (dx, x1 - p[0]), (-dy, p[1] - y0), (dy, y1 - p[1])):
        if pp == 0:
            if qq < 0: return None, None
            continue
        t = qq / pp
        if pp < 0: t0 = max(t0, t)
        else: t1 = min(t1, t)
    if t0 > t1: return None, None
    return (p[0] + dx * t0, p[1] + dy * t0), (p[0] + dx * t1, p[1] + dy * t1)

def cabin(s, x, y, w, h, light=True):
    s.poly([(x, y + h), (x, y + h * .45), (x + w, y + h * .45), (x + w, y + h)], .85); s.poly([(x - 14, y + h * .47), (x + w / 2, y), (x + w + 14, y + h * .47)], .9, False)
    for i in range(1, 6): s.line((x + 2, y + h * .45 + i * h * .1), (x + w - 2, y + h * .45 + i * h * .1), .35, 1)
    wx = x + w * .2; s.poly([(wx, y + h * .58), (wx + w * .16, y + h * .58), (wx + w * .16, y + h * .78), (wx, y + h * .78)], .8)
    if light: s.smudge((int(wx - 10), int(y + h * .55), int(wx + w * .16 + 10), int(y + h * .82)), .12)
    s.poly([(x + w * .6, y + h), (x + w * .6, y + h * .6), (x + w * .74, y + h * .6), (x + w * .74, y + h)], .8, False); s.line((x + w * .78, y + h * .1), (x + w * .78, y + h * .3), .7); s.line((x + w * .86, y + h * .18), (x + w * .86, y + h * .3), .7)
def tree(s, x, y, h):
    for i in range(5): t = i / 5; s.line((x, y - h * (1 - t * .85)), (x - h * .22 * (t + .2), y - h * (.72 - t * .6)), .6); s.line((x, y - h * (1 - t * .85)), (x + h * .22 * (t + .2), y - h * (.72 - t * .6)), .6)
    s.line((x, y - h), (x, y), .55)

def make():
    r = Sketch(seed=3); cabin(r, 150, 90, 220, 220); [tree(r, x, 330, h) for x, h in ((60, 200), (470, 230), (420, 150), (100, 140))]; r.line((20, 330), (500, 335), .5); r.save('cabin')
    r = Sketch(seed=4)
    for i in range(7): r.line((90 + i * 50, 330 - i * 38), (140 + i * 50, 330 - i * 38), .8); r.line((140 + i * 50, 330 - i * 38), (140 + i * 50, 292 - i * 38), .8)
    r.line((60, 120), (470, 120), .45); r.hatch((60, 40, 470, 118), 40, 11, .3)
    for i, (x, y) in enumerate(((190, 80), (250, 70), (320, 84), (380, 72))): r.ellipse((x, y), 10 + i * 3, 18 + i * 4, .5 + i * .12)
    r.save('stairs')
    r = Sketch(seed=5); r.poly([(170, 360), (170, 40), (350, 40), (350, 360)], .9, False); r.poly([(150, 360), (150, 25), (370, 25), (370, 360)], .55, False)
    for (a, b) in ((60, 160), (200, 330)): r.poly([(195, a), (325, a), (325, b), (195, b)], .6); r.hatch((195, a, 325, b), 60, 12, .2)
    r.ellipse((332, 210), 7, 7, .9)
    for k in range(3): r.line((400 + k * 18, 150 + k * 22), (430 + k * 18, 140 + k * 22), .8); r.line((390 + k * 22, 175 + k * 30), (420 + k * 24, 180 + k * 30), .5)
    r.save('door')
    r = Sketch(seed=6); r.poly([(120, 30), (400, 30), (400, 300), (120, 300)], .9); r.line((260, 30), (260, 300), .8); r.line((120, 165), (400, 165), .8); r.line((90, 310), (430, 310), .85); r.line((90, 322), (430, 322), .55)
    r.smudge((150, 170, 370, 300), .55); r.hatch((150, 210, 370, 298), 80, 5, .5); [tree(r, x, 160, 80) for x in (160, 230, 330, 380)]; r.save('window')
    r = Sketch(seed=7); [r.ellipse((260, y), rr, rr * .92, .85) for y, rr in ((300, 78), (190, 56), (110, 40))]; r.line((260, 112), (300, 118), .9); r.ellipse((247, 100), 3, 3, 1); r.ellipse((273, 100), 3, 3, 1)
    r.line((205, 180), (130, 140), .7); r.line((315, 180), (390, 135), .7); r.poly([(220, 148), (300, 148), (296, 160), (224, 160)], .7); r.line((288, 158), (300, 205), .7); r.line((60, 372), (460, 372), .5)
    r.line((330, 70), (350, 90), .4); r.line((345, 62), (362, 80), .4); r.save('snowman')
    r = Sketch(seed=8); r.poly([(110, 90), (410, 90), (410, 290), (110, 290)], .85); r.poly([(140, 120), (330, 120), (330, 260), (140, 260)], .7)
    for i, x in enumerate((165, 215, 280)):
        for (a, b, c, d) in ((0, 0, 30, 0), (0, 0, 0, 30), (30, 0, 30, 30), (0, 30, 30, 30), (0, 30, 0, 60), (30, 30, 30, 60), (0, 60, 30, 60)): r.line((x + a, 160 + b), (x + c, 160 + d), .85, 1)
    r.ellipse((256, 175), 3, 3, 1); r.ellipse((256, 205), 3, 3, 1); r.ellipse((370, 160), 14, 14, .7); r.ellipse((370, 220), 14, 14, .7); r.save('clock')
    r = Sketch(seed=9); r.ellipse((260, 210), 170, 70, .85); r.ellipse((260, 205), 120, 46, .6); r.line((60, 290), (470, 290), .4)
    r.line((450, 140), (470, 300), .7); r.line((60, 140), (50, 300), .7); r.hatch((170, 185, 330, 225), 30, 9, .35); r.save('plate')
    r = Sketch(seed=10); r.poly([(80, 340), (80, 110), (260, 40), (440, 110), (440, 340)], .9, False)
    for i in range(9): r.line((120 + i * 34, 140), (120 + i * 34, 340), .5)
    r.line((260, 140), (260, 340), .8); r.line((80, 340), (440, 340), .6); r.hatch((282, 160, 420, 330), 70, 10, .25)
    for k in range(4): r.line((40 + k * 10, 210 + k * 18), (70 + k * 6, 205 + k * 18), .6)
    r.save('garage')
    r = Sketch(seed=11); [tree(r, x, 360, h) for x, h in ((40, 300), (120, 250), (420, 320), (480, 260), (350, 200), (190, 210))]; r.smudge((230, 200, 320, 270), .2); r.ellipse((275, 235), 6, 6, .9); r.line((260, 380), (275, 245), .3); r.save('forest')
    r = Sketch(seed=12); r.poly([(60, 360), (480, 70)], .9, False); r.poly([(200, 360), (200, 200), (340, 200), (340, 360)], .85, False)
    for i in range(5): r.line((205 + i * 27, 205), (205 + i * 27, 356), .5)
    r.ellipse((322, 280), 5, 8, .9); r.hatch((200, 340, 340, 360), 0, 4, .4)
    for k in range(3): r.line((190 + k * 60, 372), (230 + k * 60, 372), .4)
    r.save('cupboard')
    r = Sketch(seed=13)
    for i in range(10): r.line((40 + i * 48, 340), (40 + i * 48 + 30, 60), .25, 1)
    r.smudge((120, 120, 400, 300), .6); r.smudge((200, 80, 330, 200), .45); r.save('shadow')
    r = Sketch(seed=14); r.poly([(220, 60), (300, 60), (290, 170), (230, 170)], .85); r.line((260, 30), (260, 60), .7); r.smudge((150, 120, 370, 280), .16); r.ellipse((260, 150), 12, 16, .7)
    r.line((180, 360), (180, 200), .6); r.line((340, 360), (340, 200), .6); r.line((150, 200), (370, 200), .6); r.save('light')
    r = Sketch(seed=15); r.poly([(140, 40), (380, 40), (380, 350), (140, 350)], .85)
    for i in range(5):
        for j in range(7): r.poly([(150 + j * 32, 120 + i * 44), (176 + j * 32, 120 + i * 44), (176 + j * 32, 156 + i * 44), (150 + j * 32, 156 + i * 44)], .3)
    for (i, j) in [(a, b) for a in range(3) for b in range(7)][:19]: r.line((152 + j * 32, 122 + i * 44), (174 + j * 32, 154 + i * 44), .7, 1)
    r.save('calendar')
    # the paper
    rng = np.random.default_rng(7); w, h = 1024, 1400; n = rng.random((h // 8, w // 8)); n = np.asarray(Image.fromarray((n * 255).astype(np.uint8)).resize((w, h), Image.BICUBIC), np.float32) / 255
    f = rng.random((h, w)).astype(np.float32); yy, xx = np.mgrid[0:h, 0:w]; edge = np.clip(np.minimum.reduce([xx, yy, w - xx, h - yy]) / 60, 0, 1)
    base = np.array([226, 214, 186], np.float32); c = base[None, None] * (.9 + .07 * n[..., None] + .03 * f[..., None]) * (.86 + .14 * edge[..., None])
    for y in range(140, h - 60, 56): c[y:y + 2, 40:w - 30] *= np.array([.9, .93, .97])
    c[:, 110:112] *= np.array([.97, .86, .86]); Image.fromarray(np.clip(c, 0, 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(.6)).save(os.path.join(OUT, 'paper.png'))
    # the rising shape outside a window: soft, smoky, black
    w, h = 256, 512; yy, xx = np.mgrid[0:h, 0:w] / np.array([h, w])[:, None, None]; m = np.zeros((h, w), np.float32); r2 = np.random.default_rng(3)
    for k in range(9):
        cx = .5 + (r2.random() - .5) * .35; wd = .08 + r2.random() * .14; top = .05 + r2.random() * .35
        m = np.maximum(m, np.clip(1 - np.abs(xx - cx - .05 * np.sin(yy * 9 + k)) / wd, 0, 1) * np.clip((yy - top) / .25, 0, 1))
    m = np.asarray(Image.fromarray((m * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(6)), np.float32) / 255
    img = Image.new('RGBA', (w, h), (4, 4, 5, 0)); img.putalpha(Image.fromarray((np.clip(m * 1.4, 0, 1) * 235).astype(np.uint8))); img.save(os.path.join(OUT, 'shade_rise.png'))
make(); print('journal art in', OUT)

"""Printed and hand-made things of the cabin: local map, December calendar, Emily's drawings, gift tag, clock dial, footprint and the picture in the bathroom mirror.
Writes Assets/Art/Story/*.png|jpg. Needs NumPy and Pillow; deterministic."""
import os, math, random, numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
R = os.path.dirname(os.path.dirname(os.path.abspath(__file__))); O = R + '/Assets/Art/Story/'; os.makedirs(O, exist_ok=True); SERIF = R + '/Assets/Resources/Fonts/EBGaramond.ttf'
import glob
SERIF = ([p for p in glob.glob(R + '/Assets/Resources/Fonts/EBGaramond*') if p.lower().endswith(('ttf', 'otf'))] or [None])[0]
F = lambda s: ImageFont.truetype(SERIF, s)
rnd = random.Random(20); nr = np.random.default_rng(20)
def noise(w, h, cells, seed):
    r = np.random.default_rng(seed); out = np.zeros((h, w)); a = 1
    for k in range(5):
        c = cells * 2 ** k; g = Image.fromarray((r.random((max(2, c * h // w) + 1, c + 1)) * 255).astype('uint8')).resize((w, h), Image.BICUBIC); out += np.asarray(g) / 255. * a; a *= .5
    return (out - out.min()) / (out.max() - out.min())
def paper(w, h, col, seed, stain=.1):
    n = noise(w, h, 4, seed)[..., None]; g = nr.normal(0, 2.2, (h, w, 1)); return Image.fromarray(np.clip(np.array(col)[None, None] * (1 - stain * n) + g, 0, 255).astype('uint8'))

# ---- map: the valley, the fjord, the lake with the cabin. Invented contours, real names.
W, H = 1640, 1132; n = noise(W, H, 3, 7); yy, xx = np.mgrid[0:H, 0:W]; fjord = (xx - W * .86 + 120 * np.sin(yy / 190.)) / 260. ; h = n * 1.1 - np.clip(1 - fjord * -1 * .25, 0, 1) * .0 - np.clip((xx / W - .62), 0, 1) * 1.5
base = np.where(h[..., None] < .12, [176, 199, 205], np.where(h[..., None] < .5, [206, 213, 178], np.where(h[..., None] < .75, [226, 219, 187], [238, 233, 214]))).astype(float)
lines = np.abs((h * 22) % 1 - .5) > .455; base[lines & (h > .12)] = [178, 146, 108]; base *= (.93 + .07 * noise(W, H, 5, 9))[..., None]; m = Image.fromarray(base.astype('uint8')); d = ImageDraw.Draw(m)
river = [(380 + 150 * math.sin(t * 2.3) + t * 560, 1060 - t * 760) for t in [i / 40 for i in range(41)]]; d.line(river, fill=(120, 158, 176), width=7, joint='curve'); road = [(1060 + 34 * math.sin(t * 7) + 60 * t, 1132 - t * 1132) for t in [i / 40 for i in range(41)]]; d.line(road, fill=(150, 60, 44), width=8, joint='curve'); d.line(road, fill=(226, 170, 120), width=3, joint='curve')
d.ellipse((520, 520, 700, 600), fill=(150, 184, 196), outline=(104, 140, 156), width=3); track = [(610 + t * 470, 505 - 60 * math.sin(t * 5) - 40 * t) for t in [i / 30 for i in range(31)]]
for i in range(0, 30, 2): d.line(track[i:i + 2], fill=(90, 80, 70), width=3)
d.rectangle((604, 492, 620, 506), fill=(40, 34, 30)); d.ellipse((572, 462, 652, 538), outline=(150, 36, 30), width=4)
for t, p, s, c in [('PORSANGERFJORDEN', (1290, 250), 46, (70, 104, 124)), ('Stabbursdalen', (330, 690), 54, (70, 60, 44)), ('STABBURSDALEN NASJONALPARK', (250, 330), 30, (74, 104, 66)), ('Lakselv', (1120, 930), 44, (50, 44, 38)), ('Stabbursnes', (1150, 430), 30, (50, 44, 38)), ('Stabburselva', (700, 780), 28, (70, 110, 134)), ('E6', (1088, 640), 26, (140, 50, 40)), ('Gaissene', (150, 950), 34, (96, 80, 60))]: d.text(p, t, font=F(s), fill=c)
for k in range(1, 8): d.line((k * W / 8, 0, k * W / 8, H), fill=(170, 176, 170), width=1)
for k in range(1, 6): d.line((0, k * H / 6, W, k * H / 6), fill=(170, 176, 170), width=1)
for k in (1, 2, 3): a = np.asarray(m).astype(float); x = int(k * W / 4); a[:, x - 3:x + 3] *= .9; m = Image.fromarray(a.astype('uint8'))
m.save(O + 'map_porsanger.jpg', quality=92)

# ---- calendar
W, H = 900, 1240; c = paper(W, H, [236, 230, 214], 3, .07); d = ImageDraw.Draw(c); pic = Image.new('RGB', (W - 100, 430), (14, 24, 32)); q = ImageDraw.Draw(pic)
for x in range(W): a = 90 + 60 * math.sin(x / 70) + 20 * math.sin(x / 23); q.line((x, 60 + a * .4, x, 110 + a), fill=(34, 110 + int(40 * math.sin(x / 40)), 78))
pic = pic.filter(ImageFilter.GaussianBlur(9)); q = ImageDraw.Draw(pic); q.rectangle((0, 330, W, 430), fill=(150, 166, 176))
for i in range(60): x = rnd.randint(0, W); s = rnd.randint(40, 130); q.polygon([(x, 350 - s * 1.6), (x - s * .3, 350), (x + s * .3, 350)], fill=(12, 20, 22))
c.paste(pic, (50, 50)); d.text((W / 2, 560), 'DESEMBER', font=F(84), fill=(120, 30, 26), anchor='mm')
for i, t in enumerate(['man', 'tir', 'ons', 'tor', 'fre', 'lør', 'søn']): d.text((110 + i * 114, 640), t, font=F(34), fill=(120, 30, 26) if i == 6 else (70, 64, 56), anchor='mm')
first = 6      # 1 December on a Sunday: the 20th is a Friday
for n_ in range(1, 32):
    k = n_ - 1 + first; x, y = 110 + k % 7 * 114, 710 + k // 7 * 84; d.text((x, y), str(n_), font=F(48), fill=(120, 30, 26) if k % 7 == 6 or n_ in (25, 26) else (44, 40, 36), anchor='mm')
    if n_ < 20:
        for s in (1, -1): d.line([(x - 30 + rnd.randint(-5, 5), y - 24 * s), (x + rnd.randint(-5, 5), y), (x + 30 + rnd.randint(-5, 5), y + 26 * s)], fill=(40, 60, 120), width=5)
    if n_ == 24:
        for e in range(3): d.ellipse((x - 42 + e, y - 34 - e, x + 42 - e, y + 36 + e), outline=(186, 40, 36), width=3)
        d.text((x + 4, y + 50), 'julaften!', font=F(26), fill=(186, 40, 36), anchor='mm')
c.save(O + 'calendar.jpg', quality=92)

# ---- Emily's drawings: wax crayon = many shaky strokes over toothy paper
def crayon(img, pts, col, w=7, shake=2.2, passes=3):
    lay = Image.new('L', img.size, 0); d = ImageDraw.Draw(lay)
    for _ in range(passes): d.line([(x + rnd.gauss(0, shake), y + rnd.gauss(0, shake)) for x, y in pts], fill=215, width=w, joint='curve')
    a = np.asarray(lay).astype(float) / 255 * (nr.random((img.size[1], img.size[0])) > .22); b = np.asarray(img).astype(float); return Image.fromarray((b * (1 - a[..., None]) + np.array(col) * a[..., None]).astype('uint8'))
def fill(img, box, col, step=9, slant=.25):
    x0, y0, x1, y1 = box; pts = []; y = y0; s = 0
    while y < y1: pts += [((x0, x1)[s], y), ((x1, x0)[s], y + step * slant)]; s ^= 1; y += step
    return crayon(img, pts, col, 7, 2.5, 1)
def circle(cx, cy, r, n=18): return [(cx + r * math.cos(i / n * 6.4), cy + r * math.sin(i / n * 6.4)) for i in range(n + 1)]
def person(g, x, y, s, col, hair, smile=1):
    g = fill(g, (x - s * .22, y + s * .1, x + s * .22, y + s * .62), col); g = crayon(g, circle(x, y - s * .1, s * .2), (60, 46, 40), 6); g = crayon(g, [(x - s * .2, y - s * .18), (x - s * .1, y - s * .34), (x + s * .1, y - s * .34), (x + s * .2, y - s * .16)], hair, 12)
    for k in (-1, 1): g = crayon(g, [(x + k * s * .1, y + s * .62), (x + k * s * .12, y + s)], (60, 46, 40), 6); g = crayon(g, [(x + k * s * .2, y + s * .2), (x + k * s * .42, y + s * .42)], (60, 46, 40), 6); g = crayon(g, circle(x + k * s * .07, y - s * .12, 3, 5), (30, 26, 24), 5)
    return crayon(g, [(x - s * .08, y - s * .02), (x, y + s * .03 * smile), (x + s * .08, y - s * .02)], (170, 50, 44), 5)
def sky(g, W): 
    for k in range(5): g = crayon(g, [(x, 70 + k * 22 + 26 * math.sin(x / 90 + k)) for x in range(0, W, 30)], (70, 170 - k * 10, 110), 9, 4, 1)
    return g
W, H = 1180, 840
def house(g, x, y, s, lit=True):
    for k in range(7): g = crayon(g, [(x, y + k * s * .09), (x + s, y + k * s * .09)], (122, 78, 48), 10)
    g = crayon(g, [(x - s * .1, y), (x + s * .5, y - s * .42), (x + s * 1.1, y), (x - s * .1, y)], (150, 46, 40), 12); g = fill(g, (x + s * .42, y + s * .2, x + s * .6, y + s * .6), (80, 50, 36)); return g
g = paper(W, H, [240, 236, 224], 11, .05); g = sky(g, W); x, y, s = 300, 400, 560; g = house(g, x, y, s); g = fill(g, (x + s * .68, y + s * .1, x + s * .94, y + s * .42), (238, 200, 70), 7)
wx, wy = x + s * .81, y + s * .27; g = crayon(g, circle(wx, wy - 22, 22), (50, 60, 84), 6); g = crayon(g, [(wx, wy), (wx, wy + 62)], (50, 60, 84), 18); g = crayon(g, [(wx - 26, wy - 30), (wx - 24, wy + 14)], (46, 34, 30), 9); g = crayon(g, [(wx + 26, wy - 30), (wx + 24, wy + 14)], (46, 34, 30), 9)
for k in (-1, 1): g = crayon(g, circle(wx + k * 8, wy - 24, 2, 5), (20, 20, 30), 4)
g = crayon(g, [(x + s * .68, y + s * .1), (x + s * .94, y + s * .1), (x + s * .94, y + s * .42), (x + s * .68, y + s * .42), (x + s * .68, y + s * .1)], (90, 56, 36), 9); g = fill(g, (0, 745, W, 835), (170, 196, 216), 16); g = fill(g, (40, 640, 250, 720), (120, 160, 190), 12); g = crayon(g, [(90, 650), (110, 680), (190, 680), (214, 650)], (130, 70, 40), 10); g = person(g, 170, 520 - 40, 120, (90, 120, 180), (110, 80, 50)); ImageDraw.Draw(g).text((930, 770), 'EMILY', font=F(44), fill=(160, 50, 60)); g.save(O + 'drawing_window.jpg', quality=93)
g = paper(W, H, [240, 236, 224], 12, .05); g = fill(g, (0, 660, W, 835), (186, 206, 220), 16); g = person(g, 340, 370, 300, (70, 100, 150), (90, 62, 40)); g = person(g, 590, 470, 200, (200, 70, 80), (190, 140, 70)); g = person(g, 840, 370, 300, (70, 130, 90), (50, 36, 30)); d = ImageDraw.Draw(g)
for t, px in (('PAPPA', 290), ('MEG', 555), ('MAMMA', 780)): d.text((px, 740), t, font=F(46), fill=(60, 70, 120))
g.save(O + 'drawing_family.jpg', quality=93)
g = paper(W, H, [240, 236, 224], 13, .05); g = fill(g, (0, 620, W, 835), (186, 206, 220), 16)
for r, cy in ((130, 600), (90, 410), (62, 270)): g = crayon(g, circle(590, cy, r, 26), (110, 140, 170), 9)
g = crayon(g, [(520, 330), (590, 350), (660, 330), (690, 470)], (176, 60, 50), 20); g = crayon(g, [(590, 272), (640, 284)], (226, 130, 40), 12); g = crayon(g, [(500, 400), (380, 320)], (90, 60, 40), 8); g = crayon(g, [(680, 400), (800, 330)], (90, 60, 40), 8)
for k in (-1, 1): g = crayon(g, circle(590 + k * 20, 252, 4, 6), (30, 30, 30), 7)
g.save(O + 'drawing_snowman.jpg', quality=93)
g = paper(W, H, [238, 234, 222], 14, .05); g = sky(g, W)
for i in range(13): x = 60 + i * 90 + rnd.randint(-20, 20); t = rnd.randint(220, 330); g = crayon(g, [(x, t), (x - 70, 720), (x + 70, 720), (x, t)], (34, 70, 52), 12, 4); g = crayon(g, [(x, t + 60), (x - 30, t + 180), (x + 34, t + 280), (x - 40, 690)], (34, 70, 52), 12, 6)
g = fill(g, (540, 560, 610, 640), (238, 200, 70), 7); g.save(O + 'drawing_forest.jpg', quality=93)

g = paper(512, 300, [226, 208, 168], 15, .08); d = ImageDraw.Draw(g); d.ellipse((24, 134, 50, 160), fill=(60, 40, 30)); d.text((90, 60), 'To Mum', font=F(84), fill=(150, 40, 50)); d.text((90, 170), 'NO PEEKING', font=F(58), fill=(60, 70, 130)); g.save(O + 'gift_tag.jpg', quality=93)
# ---- clock dial
for nm, col, ink in (('dial_cream', [228, 218, 190], (40, 32, 26)), ('dial_white', [232, 232, 226], (24, 24, 26))):
    g = paper(1024, 1024, col, 16, .08); d = ImageDraw.Draw(g)
    for i in range(60):
        a = i / 60 * 6.28318; r0 = 440 if i % 5 else 420; d.line((512 + r0 * math.sin(a), 512 - r0 * math.cos(a), 512 + 462 * math.sin(a), 512 - 462 * math.cos(a)), fill=ink, width=5 if i % 5 else 14)
    for i in range(1, 13): a = i / 12 * 6.28318; d.text((512 + 356 * math.sin(a), 512 - 356 * math.cos(a)), ['', 'I', 'II', 'III', 'IV', 'V', 'VI', 'VII', 'VIII', 'IX', 'X', 'XI', 'XII'][i] if nm == 'dial_cream' else str(i), font=F(104), fill=ink, anchor='mm')
    g.save(O + nm + '.jpg', quality=93)
# ---- a boot sole pressed into snow: shade and height -> normal
w, h = 256, 512; a = Image.new('L', (w, h), 0); d = ImageDraw.Draw(a); d.ellipse((62, 40, 200, 300), fill=255); d.polygon([(84, 220), (180, 220), (172, 380), (98, 380)], fill=255); d.ellipse((84, 330, 184, 470), fill=255); t = Image.new('L', (w, h), 0); d = ImageDraw.Draw(t)
for y in range(50, 470, 26): d.line((60, y, 130, y + 14, 200, y), fill=90, width=9)
A = np.asarray(a.filter(ImageFilter.GaussianBlur(5))) / 255.; hgt = -A + np.asarray(t.filter(ImageFilter.GaussianBlur(2))) / 255. * A * .9 + noise(w, h, 12, 5) * .25 * A; rim = np.asarray(a.filter(ImageFilter.GaussianBlur(16))) / 255.; hgt += rim * .35
gy, gx = np.gradient(hgt * 9); N = np.dstack([-gx, gy, np.ones_like(gx)]); N /= np.linalg.norm(N, axis=2, keepdims=True); mask = np.clip(rim * 1.6, 0, 1); col = np.dstack([np.full((h, w), v) for v in (92, 104, 118)]) * (1 - .35 * A[..., None]); Image.fromarray(np.dstack([col, A * 150]).astype('uint8'), 'RGBA').save(O + 'print_BaseColor.png'); Image.fromarray(((N * .5 + .5) * 255).astype('uint8')).save(O + 'print_Normal.png')
g = np.zeros((64, 64, 4)); yy, xx = np.mgrid[-1:1:64j, -1:1:64j]; g[..., :3] = 255; g[..., 3] = np.clip(1 - np.hypot(xx, yy), 0, 1) ** 1.5 * 255; Image.fromarray(g.astype('uint8')).save(O + 'flake.png')

"""U004-R1 textures drawn here: the shadow that lies on the snow, a doll's printed cotton, a wool plaid. Needs NumPy and Pillow. Writes Assets/Art/Story/*."""
import os, numpy as np
from PIL import Image, ImageDraw, ImageFilter
OUT = os.path.dirname(os.path.dirname(os.path.abspath(__file__))) + '/Assets/Art/Story/'; rng = np.random.default_rng(4)
# ---- a shadow with nothing casting it: root at the bottom, reaching up, dividing into long fingers. Black, alpha only
W, H = 512, 1024; S = 2; im = Image.new('L', (W * S, H * S), 0); d = ImageDraw.Draw(im)
def limb(p, ang, length, w0, w1, curl, seed, depth=0):
    r = np.random.default_rng(seed); x, y = p; n = 90
    for i in range(n):
        t = i / n; w = (w0 + (w1 - w0) * t ** .8) * (1 + .16 * np.sin(t * 17 + seed) + .10 * np.sin(t * 41 + seed * 3)); a = ang + curl * t + (.62 * np.sin(t * 7.4 + .5) if depth == 0 else .16 * np.sin(t * 6 + seed)); x += np.sin(a) * length / n; y -= np.cos(a) * length / n; d.ellipse([x - w, y - w, x + w, y + w], fill=255)
        if depth == 0 and i in (34, 52, 63): limb((x, y), a + r.choice((-1, 1)) * r.uniform(.5, .9), length * r.uniform(.16, .28), w * .42, 2, r.uniform(-1, 1), seed + i, 2)
    return x, y, a
x, y, a = limb((W * S * .5, H * S * 1.0), 0, H * S * .60, 74, 26, .05, 3)
for k, (off, ln) in enumerate(((-.62, .25), (-.30, .33), (-.02, .37), (.27, .32), (.60, .22))): limb((x + off * 40, y), a + off * .75, H * S * ln, 25, 2.5, -off * .75, 11 + k, 1)
a1 = np.asarray(im.filter(ImageFilter.GaussianBlur(5 * S)).resize((W, H), Image.LANCZOS), float) / 255; a2 = np.asarray(im.filter(ImageFilter.GaussianBlur(26 * S)).resize((W, H), Image.LANCZOS), float) / 255
n = np.asarray(Image.fromarray((rng.random((32, 16)) * 255).astype('uint8')).resize((W, H), Image.BICUBIC), float) / 255; yy = np.linspace(0, 1, H)[:, None]; xx = np.abs(np.linspace(-1, 1, W))[None]
al = np.clip(np.maximum(a1 * (.86 + .2 * n), a2 * .5), 0, 1) * np.clip((1 - xx) * 9, 0, 1) * np.clip(yy * 40, 0, 1) * np.clip((1 - yy) * 7, 0, 1); rgba = np.zeros((H, W, 4), 'uint8'); rgba[..., :3] = (2, 3, 4); rgba[..., 3] = (al * 255).astype('uint8'); Image.fromarray(rgba).save(OUT + 'tendril.png')
# ---- printed cotton: small sprigs on faded blue
N = 512; im = Image.new('RGB', (N, N), (112, 134, 150)); d = ImageDraw.Draw(im)
for i in range(8):
    for j in range(8):
        cx, cy = i * 64 + (32 if j % 2 else 0) + 16, j * 64 + 32
        for ox in (0, -N):
            for k in range(5): an = k * 1.2566 + i; px, py = cx + ox + 7 * np.cos(an), cy + 7 * np.sin(an); d.ellipse([px - 5, py - 5, px + 5, py + 5], fill=(214, 190, 178) if (i + j) % 2 else (196, 116, 104))
            d.ellipse([cx + ox - 3, cy - 3, cx + ox + 3, cy + 3], fill=(222, 190, 96)); d.line([cx + ox, cy + 9, cx + ox + 6, cy + 24], fill=(78, 98, 74), width=3)
px = np.asarray(im, float) * (1 + .05 * rng.normal(size=(N, N, 1))) * (.97 + .03 * np.sin(np.arange(N) * 1.5708)[:, None, None]); Image.fromarray(np.clip(px, 0, 255).astype('uint8')).save(OUT + 'print_cotton.jpg', quality=90)
# ---- plaid wool, tiles every 24 cm
t = np.arange(N) / N
def weave(v): c = np.full((N, 3), (92, 24, 24), float); c[(v > .08) & (v < .30)] = (30, 40, 34); c[(v > .16) & (v < .20)] = (150, 130, 84); c[(v > .55) & (v < .64)] = (30, 40, 34); c[(v > .82) & (v < .84)] = (170, 160, 140); return c
tw = ((np.arange(N)[:, None] + np.arange(N)[None]) // 4 % 2)[..., None]; px = weave(t)[:, None] * tw + weave(t)[None] * (1 - tw); px *= 1 + .07 * rng.normal(size=(N, N, 1)); Image.fromarray(np.clip(px, 0, 255).astype('uint8')).save(OUT + 'plaid_wool.jpg', quality=90); print('ok')

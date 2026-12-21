"""Woven rag runner, a striped wool cushion weave, cobwebs and a dust mote: generated here, original. -> Assets/Art/Home/*.png"""
import os, numpy as np
from PIL import Image, ImageDraw, ImageFilter
OUT = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), 'Assets', 'Art', 'Home'); rng = np.random.default_rng(11)
def weave(name, bands, w=512, h=1024, warp=4):
    """Rag weave: weft bands of torn cloth across, a fine warp along; each pick slightly different."""
    img = np.zeros((h, w, 3), np.float32); y = 0
    while y < h:
        c, t = bands[rng.integers(len(bands))]; t = int(t * rng.uniform(.6, 1.5))
        for k in range(t // 6 + 1):
            yy = y + k * 6; col = np.array(c, np.float32) * rng.uniform(.82, 1.12); line = np.clip(col[None] * (0.85 + 0.25 * rng.random((w, 1))), 0, 255)
            img[yy:yy + 6] = line[None]
            img[yy + 5:yy + 6] *= .7
        y += t
    xs = np.arange(w); warpm = (.86 + .14 * ((xs // warp) % 2))[None, :, None]; img = img[:h] * warpm
    n = rng.random((h // 4, w // 4)); n = np.asarray(Image.fromarray((n * 255).astype(np.uint8)).resize((w, h), Image.BICUBIC), np.float32)[..., None] / 255
    img *= .9 + .2 * n; Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(.5)).save(os.path.join(OUT, name + '.png'))
cream, red, sage, blue, char, ochre = (214, 202, 178), (142, 46, 40), (134, 150, 122), (70, 92, 112), (60, 56, 52), (176, 132, 64)
weave('runner_rag', [(cream, 30), (red, 22), (sage, 16), (cream, 40), (char, 8), (blue, 14), (red, 10)])
weave('rug_rag', [(blue, 30), (cream, 26), (char, 10), (ochre, 12), (sage, 18)], 1024, 1024)
weave('cushion_weave', [(red, 40), (cream, 18), (red, 30), (char, 6)], 512, 512, 3)
weave('cushion_sage', [(sage, 40), (cream, 14), (sage, 30), (ochre, 6)], 512, 512, 3)
# cobweb: radial threads and a spiral, grey on transparent
def web(name, seed, s=512):
    r = np.random.default_rng(seed); im = Image.new('L', (s, s)); d = ImageDraw.Draw(im); c = (s * .05, s * .05); n = 9
    angs = np.sort(r.uniform(0, np.pi / 2, n)); ends = [(c[0] + np.cos(a) * s * r.uniform(.75, 1.05), c[1] + np.sin(a) * s * r.uniform(.75, 1.05)) for a in angs]
    for e in ends: d.line([c, e], fill=int(r.uniform(120, 200)), width=1)
    for k in range(1, 26):
        rad = k * s * .036 * r.uniform(.95, 1.05); pts = [(c[0] + np.cos(a) * rad * r.uniform(.93, 1.06), c[1] + np.sin(a) * rad * r.uniform(.93, 1.06)) for a in angs]
        for i in range(len(pts) - 1):
            if r.random() < .88: d.line([pts[i], pts[i + 1]], fill=int(r.uniform(70, 160)), width=1)
    for _ in range(5):  # torn, hanging strands
        a = r.uniform(0, np.pi / 2); p = (c[0] + np.cos(a) * s * .5, c[1] + np.sin(a) * s * .5); d.line([p, (p[0] + r.uniform(-20, 20), p[1] + r.uniform(40, 120))], fill=110, width=1)
    a = np.asarray(im.filter(ImageFilter.GaussianBlur(.6)), np.float32); a = np.clip(a * 1.6, 0, 255).astype(np.uint8)
    o = Image.new('RGBA', (s, s), (200, 200, 196, 0)); o.putalpha(Image.fromarray(a)); o.save(os.path.join(OUT, name + '.png'))
web('cobweb_a', 1); web('cobweb_b', 2)
# a soft round mote
s = 64; yy, xx = np.mgrid[0:s, 0:s] / (s - 1) * 2 - 1; a = np.clip(1 - np.hypot(xx, yy), 0, 1) ** 2.2
o = Image.new('RGBA', (s, s), (255, 246, 232, 0)); o.putalpha(Image.fromarray((a * 255).astype(np.uint8))); o.save(os.path.join(OUT, 'dust_mote.png'))
# a folded newspaper page: masthead, rules, columns of grey 'text', a photograph
def newsprint():
    w, h = 512, 720; im = Image.new('RGB', (w, h), (204, 198, 180)); d = ImageDraw.Draw(im); r = np.random.default_rng(4)
    d.rectangle([24, 20, w - 24, 70], fill=(58, 56, 52)); d.line([24, 82, w - 24, 82], fill=(80, 78, 72), width=2)
    for a, b in [(24, 180), (190, 346), (356, w - 24)]:
        y = 96
        while y < h - 30:
            if r.random() < .12: d.rectangle([a, y, b, y + 12], fill=(90, 88, 82)); y += 22; continue
            if r.random() < .06: d.rectangle([a, y, b, y + 70], fill=(150, 146, 134)); y += 80; continue
            d.line([a, y, b - r.integers(0, 30), y], fill=(118, 114, 104), width=3); y += 8
    im.filter(ImageFilter.GaussianBlur(.7)).save(os.path.join(OUT, 'newsprint.png'))
newsprint()
print('home textures in', OUT)

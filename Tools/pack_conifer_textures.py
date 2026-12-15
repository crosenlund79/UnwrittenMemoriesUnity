"""Packs the baked branch tiles / billboards into atlases with dilated colour under the alpha.
usage: python pack_conifer_textures.py <bake dir> <prefix> <trees>"""
import sys, numpy as np
from PIL import Image, ImageFilter
spires = sys.argv[1].rstrip('/').endswith('Fir')
d, pre, nt = sys.argv[1], sys.argv[2], int(sys.argv[3])
def rd(p): return np.asarray(Image.open(p).convert('RGBA')).astype(np.float32)/255
def dilate(rgb, a):
    out = rgb*a[..., None]; w = a.copy(); acc, aw = out.copy(), w.copy()
    for r in (2, 4, 8, 16, 32, 64):
        f = lambda x: np.asarray(Image.fromarray((np.clip(x, 0, 1)*255).astype(np.uint8)).filter(ImageFilter.BoxBlur(r))).astype(np.float32)/255
        bw = f(w); bc = np.stack([f(out[..., i]) for i in range(3)], -1); m = (aw < .05) & (bw > .004)
        acc[m] = bc[m]; aw[m] = bw[m]
    res = np.where(aw[..., None] > .003, acc/np.maximum(aw, .003)[..., None], (rgb*a[..., None]).sum((0, 1))/a.sum()); return np.clip(res, 0, 1)
def spire(im):
    """The scanned fir is old and blunt. Narrow the upper crown towards a leader so the far tree line reads as firs."""
    h, w = im.shape[:2]; a = im[..., 3]; rows = np.where(a.max(1) > .3)[0]; top = rows[0]; out = np.zeros_like(im); xs = np.arange(w)
    trunk = np.average(xs, weights=a[int(h*.80):int(h*.92)].sum(0)+1e-6); crown = np.average(xs, weights=a[top:top+60].sum(0)+1e-6); reach = h*.40
    for y in range(h):
        t = np.clip((y-top)/reach, 0, 1); k = .10+.90*t**.8; cx = crown+(trunk-crown)*np.clip((y-top)/(h*.8), 0, 1)
        sx = cx+(xs-cx)/k; i = np.clip(np.round(sx).astype(int), 0, w-1); ok = (sx >= 0) & (sx < w); out[y] = im[y, i]*ok[:, None]
    return out
def build(names, cols, rows, w, h, out, flat_n):
    C = np.zeros((rows*h, cols*w, 4), np.float32); N = np.zeros((rows*h, cols*w, 3), np.float32)
    for i, n in enumerate(names):
        x, y = i % cols*w, i//cols*h; c = rd(f'{d}/{n}.png'); m = rd(f'{d}/{n}_n.png')
        if not flat_n and spires: m = np.dstack([m[..., :3], c[..., 3]]); c, m = spire(c), spire(m)
        a = c[..., 3]
        col = dilate(c[..., :3], a); C[y:y+h, x:x+w] = np.dstack([col, np.clip(a*1.35, 0, 1)])
        v = m[..., :3]*2-1; v[..., 2] = np.abs(v[..., 2]) if flat_n else v[..., 2]
        v = np.stack([v[..., 0], v[..., 1], np.maximum(v[..., 2], .35)], -1) if flat_n else np.array([0, 0, 1.])+0*v
        v /= np.linalg.norm(v, axis=-1, keepdims=True); v = v*a[..., None]+np.array([0, 0, 1])*(1-a[..., None]); N[y:y+h, x:x+w] = v*.5+.5
    Image.fromarray((C*255).astype(np.uint8)).save(f'{out}_BaseColor.png'); Image.fromarray((N*255).astype(np.uint8)).save(f'{out}_Normal.png')
build([f'tile{k}' for k in range(8)], 2, 4, 1024, 512, f'{d}/{pre}_cards', True)
build([f'bb{t}_{a}' for t in range(nt) for a in range(2)], nt*2, 1, 512, 1024, f'{d}/{pre}_billboard', False)

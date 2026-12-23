"""
Stages Claire's local Daz content for Unity. Local use only: everything it writes is git-ignored (Assets/DazLocal).

Reads   the finished Elena export of the Naughty repository (read-only) and the installed Daz texture library
Writes  Assets/DazLocal/Claire/Models/*.fbx      seven meshes: body, lashes, brows, hair, shirt, trousers, shoes
        Assets/DazLocal/Claire/Textures/*.png    HDRP-ready: base (alpha = cutout), normal, mask (R metal, G AO, A smoothness)
        Assets/DazLocal/Claire/claire.json       materials, skin hidden by clothing, joint axes, twist rules, joint correctives

  python -I Tools/claire/stage_claire.py <naughty repo> <this repo>

Deterministic (Pillow and NumPy); nothing leaves this machine.
"""
import json
import os
import shutil
import sys
from concurrent.futures import ThreadPoolExecutor

import numpy as np
from PIL import Image

Image.MAX_IMAGE_PIXELS = None
SKIN, EYES = 'elena', 'green'
# owner's specification: Elena HD, Megan Straight Hair, Card Brows 06, Genesis 9 Eyelashes, base shirt, Viking trousers, the non-Viking shoes
WEAR = {'g9_eyelashes': 'Lashes', 'g9_brows06': 'Brows', 'g9_megan': 'Hair', 'g9_shirt': 'Shirt', 'g9_lva_pant': 'Trousers', 'g9_wu_boots': 'Shoes'}


def rooted(im):
    """The strands start at slightly different heights instead of along the straight edge of the card."""
    a = np.asarray(im.convert('RGBA')).copy()
    h, w = a.shape[:2]
    rng = np.random.default_rng(7)
    start = np.repeat(rng.random(w // 4 + 1), 4)[:w] ** 1.5 * h * 0.02
    a[..., 3] = (a[..., 3] * np.clip((np.arange(h)[:, None] - start[None, :]) / (h * 0.012), 0, 1)).astype(np.uint8)
    return Image.fromarray(a)


def main(naughty, repo):
    src = os.path.join(naughty, 'Assets', 'DazLocal', 'G9')
    out = os.path.join(repo, 'Assets', 'DazLocal', 'Claire')
    for d in ('Models', 'Textures'):
        os.makedirs(os.path.join(out, d), exist_ok=True)
    m = json.load(open(os.path.join(src, 'Manifests', 'g9_elena.json'), encoding='utf-8'))
    jobs, textures = {}, {}

    def val(p, k, d=None):
        x = p.get(k)
        return d if not x or x.get('v') is None else x['v']

    def mp(p, k):
        x = p.get(k)
        f = x.get('map') if x else None
        if f and not os.path.isfile(f):
            raise SystemExit(f'missing texture: {f}')
        return f

    def load(f, mode, size):
        im = Image.open(f)
        if im.mode.startswith('I'):       # 16 bit grey
            im = Image.fromarray((np.asarray(im, dtype=np.float32) / 257).clip(0, 255).astype(np.uint8))
        im = im.convert(mode)
        n = min(size, im.size[0])
        return im if im.size == (n, n) else im.resize((n, n), Image.LANCZOS)

    def make(name, kind, size, build):
        rel = f'Assets/DazLocal/Claire/Textures/{name}.png'
        if rel not in textures:
            textures[rel] = {'kind': kind, 'size': size}
            jobs[rel] = lambda: build().save(os.path.join(repo, rel), compress_level=1)
        return rel

    def base(name, p, size, opacity=False, alpha=1.0):
        d, c = mp(p, 'Diffuse Color'), mp(p, 'Cutout Opacity') if opacity else None

        def build():
            if not c:
                return load(d, 'RGB', size)
            a = load(c, 'L', size)
            rgb = load(d, 'RGB', a.size[0]) if d else Image.new('RGB', a.size, (255, 255, 255))
            rgb = rgb.resize(a.size)
            rgb.putalpha(a.point(lambda v: int(v * alpha)))
            return rgb
        return make(name + '_base', 'alpha' if c else 'color', size, build) if d or c else None

    def normal(name, p, size):
        a, b = mp(p, 'Normal Map'), mp(p, 'Detail Normal Map')
        if not a and not b:
            return None

        def build():
            if not (a and b):
                return load(a or b, 'RGB', size)
            # HD map plus pore detail: whiteout blend
            x, y = (np.asarray(load(f, 'RGB', size), dtype=np.float32) / 127.5 - 1 for f in (a, b))
            if y.shape != x.shape:
                y = np.asarray(load(b, 'RGB', size).resize((x.shape[1], x.shape[0])), dtype=np.float32) / 127.5 - 1
            n = np.dstack([x[..., 0] + y[..., 0], x[..., 1] + y[..., 1], x[..., 2] * y[..., 2]])
            n /= np.maximum(np.linalg.norm(n, axis=2, keepdims=True), 1e-5)
            return Image.fromarray(((n * 0.5 + 0.5) * 255).round().clip(0, 255).astype(np.uint8))
        return make(name + '_normal', 'normal', size, build)

    def mask(name, p, key, size=2048):
        r, metal = mp(p, key), mp(p, 'Metallic Weight')
        k, km = float(val(p, key, .5)), float(val(p, 'Metallic Weight', 0) or 0)
        if not r and not metal:
            return None

        def build():
            a = load(r, 'L', size).point(lambda v: 255 - min(255, int(v * k))) if r else Image.new('L', (size, size), int(255 * (1 - k)))
            red = load(metal, 'L', size).resize(a.size).point(lambda v: min(255, int(v * km))) if metal else Image.new('L', a.size, 0)
            return Image.merge('RGBA', (red, Image.new('L', a.size, 255), Image.new('L', a.size, 0), a))
        return make(name + '_mask', 'mask', size, build)

    mats = {}
    skin = next(s for s in m['skins'] if s['id'] == SKIN)['surfaces']
    for n, p in skin.items():
        key = {'Fingernails': 'Nails', 'Toenails': 'Nails', 'Mouth Cavity': 'MouthCavity'}.get(n, n)
        size = 4096 if key in ('Head', 'Body', 'Arms', 'Legs') else 1024
        mats['body/' + n] = dict(name='Claire_' + key, type='skin', color=[1, 1, 1], base=base('skin_' + key, p, size), normal=normal('skin_' + key, p, size),
                                 mask=mask('skin_' + key, p, 'Specular Lobe 1 Roughness', min(size, 2048)))
    eyes = next(e for e in m['eyes'] if e['id'] == EYES)['surfaces']
    for n, p in eyes.items():
        if 'Moisture' in n:
            mats['eyes/' + n] = dict(name='Claire_EyeMoisture', type='wet', normal=None)
        else:
            mats['eyes/' + n] = dict(name='Claire_Eye', type='eye', color=[1, 1, 1], base=base('eye_green', p, 4096), normal=normal('eye_green', p, 2048), smoothness=1 - float(val(p, 'Specular Lobe 1 Roughness', .6)))
    parts = {p['id']: p['daz'] for p in m['parts']}
    for n, p in parts['mouth'].items():
        mats['mouth/' + n] = dict(name='Claire_' + n, type='mouth', color=val(p, 'Diffuse Color', [1, 1, 1]), base=base('mouth', p, 2048), normal=normal('mouth', p, 2048), mask=mask('mouth', p, 'Specular Lobe 1 Roughness'))
    for n in parts['tear']:
        mats['tear/' + n] = dict(name='Claire_Tear', type='wet', normal=None)

    wear, models, hide = {w['id']: w for w in m['wearables']}, {}, set()
    models['body'] = 'Claire_Body.fbx'
    shutil.copy2(os.path.join(naughty, m['bodyFbx']), os.path.join(out, 'Models', 'Claire_Body.fbx'))
    for i, part in WEAR.items():
        w = wear[i]
        models[part] = f'Claire_{part}.fbx'
        shutil.copy2(os.path.join(naughty, w['fbx']), os.path.join(out, 'Models', models[part]))
        hide.update(int(x) for x in w.get('hideBodyVertices') or [])
        for n, p in w['daz'].items():
            k = f'{part}/{n}'
            if p.get('shader') == 'HairCards':
                cards = os.path.join(src, 'Textures', '_generated', 'hair_cards.png')
                mats[k] = dict(name='Claire_Hair', type='hair', color=[1, 1, 1], base=make('hair_cards', 'alpha', 1024, lambda: rooted(Image.open(cards))))
            elif part == 'Hair':
                mats[k] = dict(name='Claire_HairCap', type='blend', color=val(p, 'Diffuse Color'), smoothness=.1, base=base('hair_cap', p, 2048, True, float(val(p, 'Cutout Opacity', 1))))
            elif part in ('Brows', 'Lashes'):
                tag = part.lower() + ('2' if 'Secondary' in n else '')
                mats[k] = dict(name=f'Claire_{part}' + ('2' if 'Secondary' in n else ''), type='blend', color=val(p, 'Diffuse Color'), smoothness=.35, normal=None, base=base(tag, p, 2048, True, float(val(p, 'Cutout Opacity', 1))))
            else:
                t = part.lower()
                mats[k] = dict(name='Claire_' + part, type='cloth', color=val(p, 'Diffuse Color', [1, 1, 1]), base=base(t, p, 4096), normal=normal(t, p, 4096), mask=mask(t, p, 'Glossy Roughness'))

    json.dump({
        'source': 'Naughty g9_elena, assembled ' + m['generated'], 'models': models, 'materials': mats, 'textures': textures, 'hideBodyVertices': sorted(hide),
        'joints': m['joints'], 'twists': m['twists'], 'bonesDaz': m['bonesDaz'], 'correctives': [{'shape': c['shape'], 'terms': c['terms']} for c in m['correctives']],
        'expressions': [{'id': x['id'], 'neg': x.get('neg'), 'pos': x.get('pos')} for x in m['morphs'] if x['group'] == 'Expression'],
    }, open(os.path.join(out, 'claire.json'), 'w', encoding='utf-8'), indent=1)
    with ThreadPoolExecutor(4) as pool:
        for f in [pool.submit(j) for j in jobs.values()]:
            f.result()
    print(f'[claire] {len(models)} models, {len(jobs)} textures, {len(mats)} surfaces, {len(hide)} covered skin vertices')


if __name__ == '__main__':
    main(sys.argv[1], sys.argv[2])

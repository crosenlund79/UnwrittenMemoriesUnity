"""Poly Haven maps -> HDRP maps (BaseColor[+alpha], Normal, Mask: R metal, G AO, A smoothness) + materials.json
usage: python pack_textures.py <ph dir> <project Assets/Art dir>"""
import sys, os, json, glob, shutil
from PIL import Image
import concurrent.futures as cf
ph, art = sys.argv[1], sys.argv[2]; mats = []; jobs = {}
def color(src, alpha, dst):
    if not alpha: shutil.copy(src, dst); return
    c = Image.open(src).convert('RGB'); c.putalpha(Image.open(alpha).convert('L').resize(c.size)); c.save(dst)
def mask(arm, dst, cap):
    im = Image.open(arm).convert('RGB')
    if im.width > cap: im = im.resize((cap, cap*im.height//im.width), Image.LANCZOS)
    ao, r, m = im.split(); Image.merge('RGBA', (m, ao, Image.new('L', im.size, 255), r.point(lambda v: 255-v))).save(dst)
def add(fn, *a):
    if not os.path.exists(a[1 if fn is not color else 2]): jobs[a[1 if fn is not color else 2]] = (fn, a)
for g in sorted(glob.glob(f'{ph}/models/*/*.gltf')):
    n = os.path.basename(g)[:-5]; d = json.load(open(g)); o = f'{art}/Models/{n}'; os.makedirs(o, exist_ok=True); base = os.path.dirname(g)
    if n in ('fir_tree_01', 'fir_sapling_medium', 'fir_sapling', 'tree_small_02'): o = f'{art}/Models/Conifers'; os.makedirs(o, exist_ok=True)
    uri = lambda t: d['images'][d['textures'][t['index']]['source']]['uri']
    for m in d['materials']:
        if n == 'tree_small_02' or 'twig' in m['name']: continue
        p = m.get('pbrMetallicRoughness', {}); e = dict(asset=n, name=m['name'], dir=o.split('/Assets/')[-1], mode=m.get('alphaMode', 'OPAQUE'), factor=p.get('baseColorFactor'), rough=p.get('roughnessFactor', 1), metal=p.get('metallicFactor', 1), glass='KHR_materials_transmission' in m.get('extensions', {}))
        if 'baseColorTexture' in p:
            u = uri(p['baseColorTexture']); a = None
            if e['mode'] != 'OPAQUE' or 'plant' in n:
                for c in (u.replace('_diff_', '_alpha_'), u.replace('_diff_', '_Alpha_')):
                    if os.path.exists(f'{base}/{c}'): a = f'{base}/{c}'
            s = os.path.basename(u)[:-4].replace('_diff_1k', '').replace('_diff_2k', ''); e['color'] = s+('_BaseColor.png' if a else '_BaseColor.jpg'); e['alpha'] = bool(a)
            add(color, f'{base}/{u}', a, f"{o}/{e['color']}")
        if 'normalTexture' in m:
            u = uri(m['normalTexture']); s = os.path.basename(u)[:-4].replace('_nor_gl', '').replace('_1k', '').replace('_2k', ''); e['normal'] = s+'_Normal.jpg'; add(shutil.copy, f'{base}/{u}', f"{o}/{e['normal']}")
        if 'metallicRoughnessTexture' in p:
            u = uri(p['metallicRoughnessTexture']); s = os.path.basename(u)[:-4].replace('_arm', '').replace('_1k', '').replace('_2k', ''); e['mask'] = s+'_Mask.png'; add(mask, f'{base}/{u}', f"{o}/{e['mask']}", 1024)
        mats.append(e)
for t in sorted(os.listdir(f'{ph}/textures')):
    b = f'{ph}/textures/{t}/{t}'; o = f'{art}/Surfaces'; os.makedirs(o, exist_ok=True)
    if not os.path.exists(b+'_nor_gl.jpg'): continue
    e = dict(asset=t, name=t, dir=o.split('/Assets/')[-1], mode='OPAQUE', surface=True, normal=t+'_Normal.jpg', mask=t+'_Mask.png')
    if os.path.exists(b+'_Diffuse.jpg'): e['color'] = t+'_BaseColor.jpg'; add(shutil.copy, b+'_Diffuse.jpg', f"{o}/{e['color']}")
    add(shutil.copy, b+'_nor_gl.jpg', f"{o}/{e['normal']}"); add(mask, b+'_arm.jpg', f"{o}/{e['mask']}", 1024); mats.append(e)
with cf.ThreadPoolExecutor(10) as ex: list(ex.map(lambda j: j[0](*j[1]), jobs.values()))
json.dump(dict(items=mats), open(f'{art}/materials.json', 'w'), indent=1); print(len(mats), 'materials', len(jobs), 'textures')

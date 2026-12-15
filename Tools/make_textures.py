"""Original textures: wear masks, porcelain/enamel/steel, aged mirror, typed pages, door signs, the Claire floor map.
usage: python make_textures.py <project>     HDRP mask map = R metallic, G occlusion, B detail, A smoothness"""
import sys, os, random, numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
P = sys.argv[1]; O = P + '/Assets/Art/Authored'; os.makedirs(O, exist_ok=True); rng = np.random.default_rng(11); rnd = random.Random(4)

def fbm(n, beta=1.8, lo=1, hi=1e9, seed=0, ax=1.0, ay=1.0):
    """tileable spectral noise, 0..1 by rank"""
    r = np.random.default_rng(seed); fx, fy = np.fft.fftfreq(n)*n*ay, np.fft.fftfreq(n)*n*ax; f = np.sqrt(fx[None]**2 + fy[:, None]**2); f[0, 0] = 1
    a = np.where((f >= lo) & (f <= hi), f**(-beta), 0); z = np.fft.ifft2(a*np.exp(2j*np.pi*r.random((n, n)))).real
    k = np.empty(n*n); k[np.argsort(z, axis=None)] = np.linspace(0, 1, n*n); return k.reshape(n, n)
def ss(a, b, x): t = np.clip((x-a)/(b-a), 0, 1); return t*t*(3-2*t)
def mix(a, b, t): return a*(1-t[..., None]) + b*t[..., None]
def rgb(*c): return np.array(c, float)/255
def normal(h, s):
    gx = (np.roll(h, -1, 1)-np.roll(h, 1, 1))*s; gy = (np.roll(h, -1, 0)-np.roll(h, 1, 0))*s; v = np.stack([-gx, gy, np.ones_like(h)], -1); return v/np.linalg.norm(v, axis=-1, keepdims=True)*.5+.5
def save(n, a, mode=None): Image.fromarray((np.clip(a, 0, 1)*255+.5).astype('uint8')).save(f'{O}/{n}.png')
def mask(n, metal, ao, smooth, N): save(n+'_Mask', np.stack([np.broadcast_to(metal, (N, N)), np.broadcast_to(ao, (N, N)), np.full((N, N), .5), np.broadcast_to(smooth, (N, N))], -1))
def full(c, N): return np.broadcast_to(c, (N, N, 3)).copy()

# ---- flaking / damp masks used by the layered walls
N = 1024
flake = np.clip(fbm(N, 1.7, 2, 400, 1)*.75 + fbm(N, 1.1, 12, 500, 2)*.25, 0, 1)
damp = fbm(N, 2.4, 1, 60, 3)*.8 + fbm(N, 2, 1, 200, 4, ax=3, ay=.4)*.2
grime = fbm(N, 1.5, 3, 500, 5)
sharp = ss(.46, .54, flake)
save('wall_Mask', np.stack([sharp*.55+flake*.45, damp, grime, np.ones((N, N))], -1))

# ---- enamel with chips to rust, porcelain with stains, worn steel
def enamel(name, base, chips, dirt, smooth, rust=True):
    c = full(base, N); d = fbm(N, 2, 1, 80, len(name)*7+1); c = mix(c, base*rgb(205, 190, 150), ss(.45, 1, d)*dirt)
    f = fbm(N, 1.6, 8, 400, 21)*.62+fbm(N, 2.2, 1, 12, 22)*.38; k = np.argsort(np.argsort(f, axis=None)).reshape(N, N)/(N*N); f = k; ch = ss(1-chips, 1-chips*.8, f); halo = ss(1-chips*1.9, 1-chips*.9, f)
    c = mix(c, rgb(150, 104, 62), halo*.45*rust); c = mix(c, mix(full(rgb(62, 36, 24), N), rgb(112, 60, 30), fbm(N, 1, 20, 500, 8)), ch)
    scr = ss(.985, 1, fbm(N, .8, 10, 500, 31, ax=.12, ay=2)); c = mix(c, c*.75, scr*.6)
    save(name+'_BaseColor', c); mask(name, 0, 1-ch*.35, smooth-.18*ss(.3, .9, d)*dirt-ch*.5-scr*.2-.08*fbm(N, 1, 8, 300, 9), N); save(name+'_Normal', normal(-ch*1.0+.02*f, 2.2))
enamel('enamel_white', rgb(222, 220, 208), .012, .35, .78); enamel('enamel_worn', rgb(196, 203, 190), .05, .6, .66); enamel('enamel_green', rgb(112, 138, 120), .055, .6, .6); enamel('enamel_cream', rgb(206, 194, 162), .03, .7, .6)
d = fbm(N, 2.1, 1, 120, 41); r = ss(.72, 1, fbm(N, 1.9, 2, 200, 42, ax=2.5, ay=.35)); cr = 1-ss(0, .012, np.abs(fbm(N, 1.9, 4, 300, 43)-.5))
c = mix(full(rgb(228, 226, 216), N), rgb(190, 176, 138), ss(.55, 1, d)*.45); c = mix(c, rgb(134, 92, 52), r*.4); c = mix(c, rgb(120, 112, 96), cr*.12)
save('porcelain_BaseColor', c); mask('porcelain', 0, 1, .9-.22*ss(.5, 1, d)-.25*r, N); save('porcelain_Normal', normal(d*.02-cr*.05, 1))
d = fbm(N, 1.6, 2, 300, 51); b = fbm(N, .7, 6, 500, 52, ax=.1, ay=3); ru = ss(.8, .95, fbm(N, 1.7, 3, 400, 53))
c = mix(full(rgb(168, 168, 164), N), rgb(112, 108, 100), d*.5); c = mix(c, rgb(96, 60, 38), ru*.7); save('steel_BaseColor', c); mask('steel', 1-ru*.85, 1-ru*.3, .72-.2*b-.2*d-ru*.35, N); save('steel_Normal', normal(b*.15+ru*.4, .8))

# ---- silvered mirror: black spotting from the edges, streaks, dust
y, x = np.mgrid[0:N, 0:N]/N; e = np.minimum(np.minimum(x, 1-x), np.minimum(y, 1-y)); n1 = fbm(N, 1.5, 4, 400, 61)
loss = ss(.0, .5, (.13-e)*4.2+(n1-.55)*1.15); spots = ss(.955, .985, fbm(N, 1.1, 20, 300, 62))*ss(.35, 0, e); loss = np.clip(loss+spots, 0, 1); film = fbm(N, 2, 1, 120, 63, ax=2, ay=.5)
c = mix(full(rgb(214, 216, 212), N), rgb(34, 28, 22), loss); save('mirror_BaseColor', c); mask('mirror', 1-loss*.9, 1, .985-.05*ss(.5, 1, film)-.45*loss, N); save('mirror_Normal', normal(loss*.2, .6))
# condensation/dirt film for glass: alpha = opacity
f = ss(.35, 1, fbm(N, 2, 1, 200, 71))*.5+ss(.25, 0, e)*.45+ss(.8, 1, fbm(N, 1.4, 3, 500, 72, ax=4, ay=.3))*.3; c = full(rgb(128, 120, 98), N); save('glassdirt_BaseColor', np.dstack([c, np.clip(.07+f*.5, 0, .85)])); mask('glassdirt', 0, 1, .95-.5*np.clip(f, 0, 1), N)

# ---- typed prose. Hers, not her biography: fragments that contradict one another.
def font(names, s):
    for n in names:
        try: return ImageFont.truetype(n, s)
        except OSError: pass
    return ImageFont.load_default(s)
TYPE = lambda s: font(['cour.ttf', 'DejaVuSansMono.ttf'], s); SERIF = lambda s: font(['times.ttf', 'georgia.ttf'], s); HAND = lambda s: font(['segoesc.ttf', 'Inkfree.ttf', 'comic.ttf'], s); SANS = lambda s: font(['bahnschrift.ttf', 'arialbd.ttf'], s)
TEXT = ["The corridor was longer on the way back.", "She counted the doors again and arrived at a different number, which did not surprise her, because the number had been different yesterday as well.",
 "There is a smell that belongs to floors that are washed at night. I have written it four times now and each time I have put a different building around it.", "He asked whether I remembered the lake. I said I could see it from where I was sitting.",
 "That was not what he had asked.", "In the first draft there is a window. In the second there is only the place where the light would have come from.", "Someone has been correcting these pages. The handwriting is very like mine.",
 "I do not think this happened. I think I wrote it down so carefully that it began to.", "She turned the handle the way one turns the page of somebody else's letter."]
def paper(w, h, seed, tint=(232, 224, 200)):
    k = max(w, h); g = fbm(k, 2, 1, 80, seed)[:h, :w]; g2 = fbm(k, .6, 60, 1e9, seed+1)[:h, :w]; yy, xx = np.mgrid[0:h, 0:w]; e = np.minimum(np.minimum(xx, w-xx), np.minimum(yy, h-yy))/w
    c = np.broadcast_to(rgb(*tint), (h, w, 3))*(1-.05*g[..., None]-.03*g2[..., None]); c = mix(c, c*rgb(226, 200, 150), ss(.06, 0, e-.02*g)*.45); return Image.fromarray((c*255).astype('uint8'))
def typed(seed, title=None):
    im = paper(1024, 1448, seed); dr = ImageDraw.Draw(im); r = random.Random(seed); f = TYPE(27); yy = 150
    if title: dr.text((512, 250), title, font=TYPE(34), fill=(38, 34, 40), anchor='mm'); yy = 420
    for para in r.sample(TEXT, 7):
        line = '    '
        for w in para.split()+[None]:
            if w is None or len(line)+len(w) > 46:
                xx = 140
                for ch in line:
                    v = r.randint(0, 46); dr.text((xx+r.uniform(-.6, .6), yy+r.uniform(-1.2, 1.2)), ch, font=f, fill=(30+v, 27+v, 34+v)); xx += 16.2
                if r.random() < .09: dr.line((140+16*8, yy+17, 140+16*r.randint(16, 34), yy+15), fill=(40, 36, 44), width=3)
                yy += 46; line = ''
            if w: line += w+' '
        yy += 12
        if yy > 1300: break
    dr.text((880, 80), str(seed % 90+31), font=f, fill=(50, 46, 52))
    if seed % 2: dr.text((r.randint(520, 640), r.randint(700, 1100)), r.choice(['no - the other door', 'was it raining?', 'whose voice?']), font=HAND(38), fill=(92, 44, 48))
    return im
for i in range(3): typed(100+i*17).save(f'{O}/page_{i}.jpg', quality=90)
im = paper(1024, 724, 8, (226, 214, 178)); dr = ImageDraw.Draw(im); dr.multiline_text((90, 110), 'check the\norder of the rooms\n\n  - who tells it?\n  - why the hospital', font=HAND(62), fill=(40, 44, 70), spacing=16); im.save(f'{O}/note.jpg', quality=90)

# ---- door signs. Upper plate: memory ID. Lower plate: reserved, blank.
def plate(text, seed, w=1024, h=368):
    c = np.asarray(Image.open(f'{O}/enamel_cream_BaseColor.png').resize((1024, 1024)))[(seed*97) % 600:][:h]/255.; im = Image.fromarray((np.clip(c*1.03, 0, 1)*255).astype('uint8')); dr = ImageDraw.Draw(im, 'RGBA'); ink = (28, 42, 40, 235)
    dr.rounded_rectangle((26, 24, w-26, h-24), 22, outline=ink, width=7)
    if text: dr.text((w/2, 92), 'M E M O R Y   I D', font=SANS(46), fill=ink, anchor='mm'); dr.text((w/2, 224), text, font=SANS(176), fill=ink, anchor='mm')
    a = np.asarray(im)/255.; wear = ss(.94, .97, fbm(1024, 1.5, 6, 400, seed+200)[:h]); return Image.fromarray((mix(a, c*.93, wear)*255).astype('uint8'))
IDS = ['4711', '4712', '4713', '4714', '4715', '4716', '4718', '5213', '5224', '6012', '6017']
for i, t in enumerate(IDS): plate(t, i+1).save(f'{O}/sign_{t}.jpg', quality=91)
plate('', 40).save(f'{O}/sign_blank.jpg', quality=91)

# ---- the floor map. Metres, same plan as Assets/Scripts/Editor/HallBuilder.cs, except where it should not be.
W, H = 2048, 1300; im = paper(W, H, 77, (222, 214, 188)); dr = ImageDraw.Draw(im); ink = (44, 58, 72); s = 37; ox, oy = 560, 1130
def R(x0, z0, x1, z1, w=7, fill=None): dr.rectangle((ox+x0*s, oy-z1*s, ox+x1*s, oy-z0*s), outline=ink, width=w, fill=fill)
def T(x, z, t, z_=40): dr.text((ox+x*s, oy-z*s), t, font=SANS(z_), fill=ink, anchor='mm')
dr.text((120, 120), 'Claire', font=SERIF(118), fill=ink, anchor='lm'); dr.line((120, 196, 660, 196), fill=ink, width=4)
for args in ((-1.5, 0, 1.5, 18), (-4, 18, 4, 26), (4, 20.5, 22, 23.5)): R(*args, fill=(214, 206, 180))
for x0, z0, x1, z1, t in ((-6.5, 2.5, -1.5, 7, '4711'), (-6.5, 7, -1.5, 11.5, '4713'), (-6.5, 11.5, -1.5, 17, '4715'), (1.5, 2.5, 6.5, 7, '4712'), (1.5, 7, 6.5, 11.5, '4714'), (1.5, 11.5, 6.5, 17.5, '4716'), (-9, 19, -4, 25, '4718'), (6, 23.5, 11, 28, '5213'), (12, 23.5, 17, 28, '5224'), (8, 16, 13, 20.5, '6012'), (15, 16, 20, 20.5, '6017'), (-1.5, -3, 1.5, 0, '')): R(x0, z0, x1, z1); T((x0+x1)/2, (z0+z1)/2, t)
# the passage that closes the loop on paper only, and a room with no number
for a, b in (((20.5, 20.5), (20.5, 6)), ((20.5, 6), (6.5, 6)), ((22, 20.5), (22, 4.5)), ((22, 4.5), (6.5, 4.5))): dr.line((ox+a[0]*s, oy-a[1]*s, ox+b[0]*s, oy-b[1]*s), fill=ink, width=7)
R(11, 8, 17, 13); dr.ellipse((ox+13.7*s, oy-10.8*s, ox+14.3*s, oy-10.2*s), fill=(120, 40, 36))
a = np.asarray(im)/255.; w1 = ss(.6, .95, fbm(2048, 2, 1, 60, 301)[:H]); fold = np.exp(-((np.arange(W)/W-.335)/.0018)**2)+np.exp(-((np.arange(W)/W-.668)/.0018)**2); a = mix(a, a*rgb(214, 190, 140), w1*.6); a = mix(a, np.ones_like(a)*.82, np.broadcast_to(fold*.35, (H, W)))
Image.fromarray((np.clip(a, 0, 1)*255).astype('uint8')).save(f'{O}/map_claire.jpg', quality=92)
# soft-edged round cookie noise and a steam mask for the bathroom mirror
st = np.clip(.74+.5*(fbm(N, 2.2, 1, 80, 81)-.5)-.62*ss(.50, .16, np.sqrt(((x-.5)*1.25)**2+(y-.47)**2)), 0, 1); drip = ss(.9, 1, fbm(N, 1.4, 3, 400, 82, ax=6, ay=.16)); save('steam_BaseColor', np.dstack([full(rgb(176, 180, 176), N), np.clip(st*(1-drip*.6), 0, 1)]))
print('ok', len(os.listdir(O)))

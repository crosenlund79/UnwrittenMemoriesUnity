"""Cuts the generated takes into game-ready clips: single footsteps, seamless loops, trimmed events, level-matched voice.
usage: python prepare_generated_audio.py <takes dir> <project>"""
import sys, os, glob, subprocess, numpy as np
src, out = sys.argv[1], sys.argv[2]+'/Assets/Audio/Generated'; os.makedirs(out, exist_ok=True); SR = 48000
def load(f, ch): return np.frombuffer(subprocess.run(['ffmpeg', '-v', 'error', '-i', f, '-ac', str(ch), '-ar', str(SR), '-f', 'f32le', '-'], capture_output=True, check=True).stdout, np.float32).reshape(-1, ch).copy()
def save(n, x, peak=None, rms=None, tail=0):      # tail: silence for the room's answer, which ends when the clip does
    if peak is not None: x = x*(10**(peak/20)/max(1e-6, np.abs(x).max()))
    if rms is not None: x = x*(10**(rms/20)/max(1e-6, np.sqrt((x**2).mean()))); x = np.tanh(x*.9)/.9 if np.abs(x).max() > .95 else x
    if tail: x = np.concatenate([x, np.zeros((int(tail*SR), x.shape[1]), np.float32)])
    subprocess.run(['ffmpeg', '-v', 'error', '-y', '-f', 'f32le', '-ar', str(SR), '-ac', str(x.shape[1]), '-i', '-', '-c:a', 'libvorbis', '-q:a', '6', f'{out}/{n}.ogg'], input=x.astype(np.float32).tobytes(), check=True)
def env(x, w=.01): k = int(SR*w); m = np.abs(x).max(1); return np.sqrt(np.convolve(m**2, np.ones(k)/k, 'same'))
def fade(x, a, b):
    a, b = int(a*SR), int(b*SR); x = x.copy()
    if a: x[:a] *= np.linspace(0, 1, a)[:, None]
    if b: x[-b:] *= np.linspace(1, 0, b)[:, None]**1.5
    return x
def hits(x, gap, thr=.22):   # onsets: the envelope rising through a share of its usual peak
    e = env(x); p = np.percentile(e, 99.2); r = []; i = 0; n = len(e)
    while i < n:
        if e[i] > p*thr:
            j = i
            while j > 0 and i-j < SR*.04 and e[j] > p*.05: j -= 1
            r.append(j); i += int(gap*SR)
        else: i += 48
    return r, e
def trim(x, db=-46):
    e = env(x); t = e.max()*10**(db/20); w = np.where(e > t)[0]; return x[max(0, w[0]-480):min(len(x), w[-1]+2400)]
for f in sorted(glob.glob(src+'/*.mp3')):
    n = os.path.splitext(os.path.basename(f))[0]
    if n.startswith('steps_'):
        x = load(f, 1); h, e = hits(x, .34); cuts = []
        for a, b in zip(h, h[1:]+[len(x)]):
            c = x[a:min(b-int(.03*SR), a+int(.55*SR))]
            if len(c) > .22*SR: cuts.append((np.abs(c).max(), c))
        med = np.median([p for p, _ in cuts]); cuts = [c for p, c in cuts if med*.45 < p < med*2.2][:10]
        for i, c in enumerate(cuts): save(f'step_{n[6:]}_{i+1}', fade(c, .003, .09), rms=-21, tail=.9)
        print(n, len(cuts))
    elif n in ('tap_drip', 'fluorescent_ticks', 'twig_snap', 'branches_creak', 'metal_settle'):
        x = load(f, 1); h, e = hits(x, {'tap_drip': .5, 'fluorescent_ticks': .5, 'twig_snap': .6, 'branches_creak': 2.2, 'metal_settle': 1.6}[n]); k = 0; keep = {'tap_drip': 1.1, 'fluorescent_ticks': .6, 'twig_snap': 1.2, 'branches_creak': 4, 'metal_settle': 2.4}[n]
        for a, b in zip(h, h[1:]+[len(x)]):
            c = x[a:min(b, a+int(keep*SR))]
            if len(c) > .25*SR and k < 7: k += 1; save(f'{n}_{k}', fade(c, .003, min(.4, len(c)/SR*.4)), peak=-3, tail=1.2)
        print(n, k)
    elif n.endswith('_loop') or n == 'trolley_roll':
        x = load(f, 2 if 'wind' in n or 'lap' in n else 1); s = int(1.5*SR); x = x[int(.15*SR):len(x)-int(.15*SR)]; t = np.linspace(0, 1, s)[:, None]; y = x[s:].copy(); y[-s:] = y[-s:]*np.cos(t*np.pi/2)+x[:s]*np.sin(t*np.pi/2)   # the tail dissolves into the head
        save(n, y, rms=-24); print(n, round(len(y)/SR, 1))
    elif n.startswith('vo_'):
        x = trim(load(f, 1)); save(n, fade(x, .01, .08), rms=-20); print(n, round(len(x)/SR, 2))
    else:
        x = trim(load(f, 1)); save(n, fade(x, .004, .15), peak=-3, tail=1.2); print(n, round(len(x)/SR, 2))

# ---- recovered recordings the game uses: loops made seamless, one-shots given room for their reverb
L = sys.argv[2]+'/Assets/Audio/Legacy/'; out = sys.argv[2]+'/Assets/Audio/Derived'; os.makedirs(out, exist_ok=True)
def loop(n, f, ch=2, rms=-24, lp=None, hp=None, cut=None):
    x = load(f, ch)
    if cut: x = x[:int(cut*SR)]
    if lp or hp:
        X = np.fft.rfft(x, axis=0); fr = np.fft.rfftfreq(len(x), 1/SR); g = np.ones(len(fr))
        if lp: g /= np.sqrt(1+(fr/lp)**4)
        if hp: g *= (fr/hp)**2/np.sqrt(1+(fr/hp)**4)
        x = np.fft.irfft(X*g[:, None], len(x), axis=0)
    x = x[int(.1*SR):-int(.1*SR)]; s = int(min(3, len(x)/SR/5)*SR); t = np.linspace(0, 1, s)[:, None]; y = x[s:].copy(); y[-s:] = y[-s:]*np.cos(t*np.pi/2)+x[:s]*np.sin(t*np.pi/2); save(n, y, rms=rms)
A = L+'Ambience/'
loop('bed_forest_night', A+'amb_forest_night_1.ogg'); loop('bed_cabin_air', A+'amb_cabin_room_1.ogg', lp=2600); loop('bed_room_tone', A+'amb_room_tone.ogg', lp=1400); loop('bed_drone_low', A+'amb_drone_low.ogg', lp=500)
loop('bed_window_wind', A+'wind.ogg', hp=180, lp=2200); loop('bed_wind_muffled', src+'/wind_conifers_loop.mp3', lp=330); loop('loop_bulb_hum', A+'bulb_hum_2.ogg', 1)
save('breath_tired', fade(load(L+'Body/claire_breathing_2.ogg', 1)[:int(4.6*SR)], .05, .7), rms=-27)
def pad(n, files, rms=None, tail=1.2):
    for i, f in enumerate(files): save(f'{n}_{i+1}', fade(trim(load(L+f+'.ogg', 1)), .002, .04), peak=None if rms else -3, rms=rms, tail=tail)
pad('step_lino', [f'Footsteps/footstep_{i:02}' for i in (1, 2, 4, 5, 6, 7, 8, 10, 11, 12)], -22, .9); pad('step_tile', [f'Footsteps/footstep_{i:02}' for i in (3, 9, 13, 14, 16, 17, 23, 24)], -22, 1.1)
pad('door_open', ['Doors/door_open_1', 'Doors/door_open_2']); pad('door_close', ['Doors/door_close_1', 'Doors/door_close_2']); pad('door_creak', ['Doors/door_creak_slow_1', 'Doors/door_creak_slow_2']); pad('door_locked', ['Doors/door_locked_1', 'Doors/door_locked_2'])
pad('pipes', [f'Ambience/amb_pipe_knocking_{i}' for i in (1, 2, 3, 4)], tail=1.6); pad('far_steps', ['Ambience/amb_phantom_steps_1', 'Ambience/amb_phantom_steps_2'], tail=1.6); pad('building_creak', [f'Ambience/amb_building_creak_{i}' for i in (1, 2, 3, 4)]); pad('cabin_creak', ['Ambience/amb_cabin_wood_creak_1', 'Ambience/amb_cabin_wood_creak_2'])
pad('whispers', ['Ambience/amb_whisper'], tail=1.6); pad('cloth', ['Body/player_cloth_rustle_1', 'Body/player_cloth_rustle_2'], tail=.3); pad('drip_puddle', ['Ambience/bsm_drip_puddle_1'])
print(len(os.listdir(out)), 'derived')

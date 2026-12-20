"""Cached ElevenLabs takes (Tools/audio_raw/u003/*.mp3) -> game clips in Assets/Audio/Generated/U003/*.ogg. Needs ffmpeg and NumPy. Safe to re-run; pass names to redo some.
World sounds: mono, trimmed, peak-matched. Loops: seamless. Voices: trimmed, level-matched, dry (the game places them in the room).
Emily: the dry source stays in audio_raw; the clip is a memory of it: far behind a wall, blurred by a small soft room. Replace either half without the other."""
import sys, os, glob, subprocess, numpy as np, concurrent.futures as cf
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__))); RAW = ROOT + '/Tools/audio_raw/u003'; OUT = ROOT + '/Assets/Audio/Generated/U003'; SR = 44100; os.makedirs(OUT, exist_ok=True)
BED = ('winter_forest_loop', 'forest_deep_loop', 'house_night_loop', 'loft_loop', 'garage_loop', 'menu_loop')   # stereo air; every other loop is a positioned source
QUIET = {'step_man': -9, 'step_child': -12, 'dread_swell': -6}
def load(p, ch): return np.frombuffer(subprocess.run(['ffmpeg', '-v', 'error', '-i', p, '-ac', str(ch), '-ar', str(SR), '-f', 'f32le', '-'], capture_output=True, check=True).stdout, np.float32).reshape(-1, ch).astype(np.float64)
def save(x, p): subprocess.run(['ffmpeg', '-v', 'error', '-y', '-f', 'f32le', '-ar', str(SR), '-ac', str(x.shape[1]), '-i', '-', '-c:a', 'libvorbis', '-q:a', '6', p], input=np.clip(x, -.98, .98).astype(np.float32).tobytes(), check=True)
def trim(x, db, pre=.01, post=.12):
    a = np.abs(x).max(1); on = np.where(a > a.max() * 10 ** (db / 20))[0]; return x[max(0, on[0] - int(pre * SR)):min(len(x), on[-1] + int(post * SR))]
def fade(x, i, o): n, m = int(i * SR), min(int(o * SR), len(x) // 2); x[:n] *= np.linspace(0, 1, n)[:, None]; x[-m:] *= np.linspace(1, 0, m)[:, None] ** 1.5; return x
def filt(x, lo, hi, order=4):   # zero-phase, in the frequency domain
    X = np.fft.rfft(x, axis=0); f = np.fft.rfftfreq(len(x), 1 / SR)[:, None]; return np.fft.irfft(X / np.sqrt(1 + (f / hi) ** (2 * order)) * (1 / np.sqrt(1 + (lo / np.maximum(f, 1)) ** 4)), len(x), axis=0)
def memory(x, seed):
    r = np.random.default_rng(seed); n = int(1.5 * SR); t = np.arange(n) / SR; ir = r.normal(size=n) * np.exp(-t * 4.2) * np.minimum(1, t / .03); x = np.vstack([x, np.zeros((n, 1))]); L = len(x) + n
    wet = np.fft.irfft(np.fft.rfft(x[:, 0], L) * np.fft.rfft(ir, L), L)[:len(x), None]; wet /= np.abs(wet).max() + 1e-9; dry = x / (np.abs(x).max() + 1e-9)
    return filt(dry * .45 + wet * .75, 160, 620, 2)
def one(p):
    n = os.path.basename(p)[:-4]; loop = '_loop' in n; x = load(p, 2 if n[:-2] in BED else 1)
    if loop:
        c = int(.08 * SR); x = x[c:-c]; s = int(1.5 * SR); o = x[s:].copy(); t = np.linspace(0, np.pi / 2, s)[:, None]; o[-s:] = o[-s:] * np.cos(t) + x[:s] * np.sin(t); x = o * (10 ** (-24 / 20) / np.sqrt((o ** 2).mean()))
    elif n.startswith('vo_'):
        x = trim(x, -44, .03, .2); x = filt(x, 70, 16000)
        if n.startswith('vo_e_'): x = memory(x, abs(hash(n)) % 999)
        e = np.sqrt((x ** 2).mean()); x = np.tanh(x * (10 ** (-20 / 20) / e) * 1.0); x = fade(x, .01, .15)
    else: x = trim(x, -46); x = fade(x * (10 ** (QUIET.get(n[:-2], -3) / 20) / np.abs(x).max()), .003, .15)
    save(x, f'{OUT}/{n}.ogg'); return n, round(len(x) / SR, 2)
if __name__ == '__main__':
    fs = [f for f in sorted(glob.glob(RAW + '/*.mp3')) if len(sys.argv) < 2 or any(os.path.basename(f).startswith(a) for a in sys.argv[1:])]
    with cf.ThreadPoolExecutor(6) as ex: r = list(ex.map(one, fs))
    print(len(r), 'clips'); print([x for x in r if x[0].startswith(('vo_', 'step', 'chop', 'beep'))])

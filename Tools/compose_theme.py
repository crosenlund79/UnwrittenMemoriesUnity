"""The main theme of Unwritten Memories, written and played here: felt piano, one distant cello, uneasy air. Original work, no samples, no outside service, no credits.
Writes Assets/Audio/Generated/U003/theme_main_1.ogg (menu, loops through its own silence), theme_broken_1.ogg (the house remembers it wrongly) and theme_close_1.ogg (the end of the evening).
To replace any of them, put another recording under the same name. Needs NumPy and ffmpeg. usage: python Tools/compose_theme.py"""
import os, subprocess, numpy as np
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__))); OUT = ROOT + '/Assets/Audio/Generated/U003/'; SR = 44100; rng = np.random.default_rng(1220)
NOTE = {n: i for i, n in enumerate(['C', 'C#', 'D', 'D#', 'E', 'F', 'F#', 'G', 'G#', 'A', 'Bb', 'B'])}
def hz(n, cents=0): return 440 * 2 ** ((NOTE[n[:-1]] + 12 * (int(n[-1]) + 1) - 69) / 12 + cents / 1200)
def lowpass(x, fc, order=2): X = np.fft.rfft(x, axis=0); f = np.fft.rfftfreq(len(x), 1 / SR); g = 1 / np.sqrt(1 + (f / fc) ** (2 * order)); return np.fft.irfft(X * (g if x.ndim == 1 else g[:, None]), len(x), axis=0)
def band(x, lo, hi): X = np.fft.rfft(x); f = np.fft.rfftfreq(len(x), 1 / SR); return np.fft.irfft(X / np.sqrt(1 + (f / hi) ** 6) / np.sqrt(1 + (lo / np.maximum(f, 1)) ** 6), len(x))

def piano(n, vel=.6, dur=9., cents=0, broken=0.):
    """An upright with felt between hammer and string: three strings a note, stiff partials, two-stage decay, the knock of the action."""
    f0 = hz(n, cents); t = np.arange(int(dur * SR)) / SR; out = np.zeros((len(t), 2)); B = 1.2e-4 * (f0 / 220) ** 1.4; bright = 520 + 1500 * vel ** 1.6
    for s, det in enumerate((-.9, .15, 1.1)):
        for k in range(1, 26):
            f = f0 * 2 ** (det * (1 + 3 * broken) / 1200) * k * np.sqrt(1 + B * k * k)
            if f > 9000: break
            a = np.exp(-f / bright) * abs(np.sin(np.pi * k / 7.6)) / k ** .55 * (1 + .25 * rng.normal()); d1 = (1.5 + 1.1 * k ** .75) * (f0 / 260) ** .35; d2 = d1 * .17
            env = .74 * np.exp(-t * d1) + .26 * np.exp(-t * d2); w = np.sin(2 * np.pi * f * t + rng.uniform(0, 6.28)) * env * a; pan = .5 + .12 * (s - 1) + .05 * np.sin(k); out[:, 0] += w * np.sqrt(1 - pan); out[:, 1] += w * np.sqrt(pan)
    on = 1 - np.exp(-t / (.006 + .006 * (1 - vel))); out *= on[:, None]; kn = band(rng.normal(size=int(.12 * SR)), 70, 420) * np.exp(-np.arange(int(.12 * SR)) / SR * 45); kn *= .05 / (np.abs(kn).max() + 1e-9); out /= np.abs(out).max(); out[:len(kn)] += kn[:, None]
    rel = int(.5 * SR); out[-rel:] *= np.linspace(1, 0, rel)[:, None] ** 2; return out * vel

def cello(n, dur, vel=.5, n2=None, cents=0):
    """A bowed string far down the hall: saw-like source with drifting vibrato and bow noise through the body's resonances. Slides to n2 near the end if given."""
    t = np.arange(int(dur * SR)) / SR; f = np.full(len(t), hz(n, cents))
    if n2: k = np.clip((t - dur * .55) / .7, 0, 1); k = k * k * (3 - 2 * k); f = hz(n, cents) * (hz(n2, cents) / hz(n, cents)) ** k
    drift = np.interp(t, np.arange(0, dur + 1, .5), rng.normal(size=len(np.arange(0, dur + 1, .5)))) * 5; vib = 11 * np.clip((t - 1) / 2, 0, 1) * np.sin(2 * np.pi * np.cumsum(4.7 + .25 * drift / 5) / SR); ph = 2 * np.pi * np.cumsum(f * 2 ** ((drift + vib) / 1200)) / SR; x = np.zeros(len(t))
    for k in range(1, 30):
        fk = hz(n) * k; body = 1 / (1 + ((fk - 220) / 90) ** 2) + .9 / (1 + ((fk - 420) / 130) ** 2) + .35 / (1 + ((fk - 900) / 350) ** 2) + .1
        if fk < 5000: x += np.sin(k * ph + k * .7) / k * body
    x += band(rng.normal(size=len(t)), 500, 2600) * .10 * (1 + .6 * np.sin(ph)); env = np.clip(t / 2.4, 0, 1) ** 1.6 * np.clip((dur - t) / 2.8, 0, 1) ** 1.4 * (1 + .12 * np.sin(2 * np.pi * .23 * t)); x *= env; return (x / np.abs(x).max() * vel)[:, None] * np.array([[.62, .78]])

def air(dur, root='D1', vel=.1):
    """What lies under it: a fifth that is never quite in tune, and metal that someone is almost touching."""
    t = np.arange(int(dur * SR)) / SR; out = np.zeros((len(t), 2)); f0 = hz(root)
    for k, (r, a) in enumerate(((1, 1), (2.003, .6), (2.986, .28), (4.02, .12), (5.31, .05), (8.43, .035))):
        for c in (0, 1): lfo = .6 + .4 * np.sin(2 * np.pi * (.021 + .013 * k + .004 * c) * t + k * 1.7 + c); out[:, c] += a * lfo * np.sin(2 * np.pi * f0 * r * (1 + .0012 * c) * t + k)
    for c in (0, 1): n = band(rng.normal(size=len(t)), 180, 700); n *= (.5 + .5 * np.sin(2 * np.pi * .037 * t + c)) ** 2; out[:, c] += n / np.abs(n).max() * .22
    e = np.clip(t / 8, 0, 1) * np.clip((dur - t) / 9, 0, 1); return out / np.abs(out).max() * e[:, None] * vel

def room(x, secs, wet, damp):
    n = int(secs * SR); t = np.arange(n) / SR; tail = np.vstack([x, np.zeros((n, 2))]); L = len(tail) + n; out = np.zeros_like(tail)
    for c in (0, 1): ir = lowpass(rng.normal(size=n), damp) * np.exp(-t * 6.2 / secs) * np.clip(t / .035, 0, 1); ir /= np.sqrt((ir ** 2).sum()); out[:, c] = np.fft.irfft(np.fft.rfft(tail[:, c], L) * np.fft.rfft(ir, L), L)[:len(tail)]
    return tail * (1 - wet * .4) + out * wet
class Score:
    def __init__(s, secs): s.x = np.zeros((int(secs * SR), 2))
    def add(s, at, y, gain=1.): i = int(at * SR); e = min(len(s.x), i + len(y)); s.x[i:e] += y[:e - i] * gain; return s
def write(x, name, peak=-4.5):
    x = x / np.abs(x).max() * 10 ** (peak / 20); f = int(.02 * SR); x[:f] *= np.linspace(0, 1, f)[:, None]; g = int(2.5 * SR); x[-g:] *= np.linspace(1, 0, g)[:, None] ** 1.5
    subprocess.run(['ffmpeg', '-v', 'error', '-y', '-f', 'f32le', '-ar', str(SR), '-ac', '2', '-i', '-', '-c:a', 'libvorbis', '-q:a', '6', OUT + name + '.ogg'], input=np.clip(x, -.98, .98).astype(np.float32).tobytes(), check=True); print(name, round(len(x) / SR, 1), 's')

# The motif: D F E A ... C#. Up a third, half a step back, a fall, and then the leading note, left hanging. It is a question nobody answers.
B = 1.18   # seconds a beat, about 51 a minute
def motif(sc, at, notes=('D4', 'F4', 'E4', 'A3', 'C#4'), vel=.6, gain=1., when=(0, 1, 2, 3.5, 6), bend=None):
    for i, (n, w) in enumerate(zip(notes, when)): sc.add(at + w * B + rng.normal() * .018, piano(n, vel * (1 - .07 * i) * (1 + .05 * rng.normal()), 10, 0 if bend is None else bend[i]), gain)

def main():
    s = Score(104); s.add(0, air(100, 'D1', .085))
    motif(s, 2.0, vel=.55)                                                       # alone
    b = 2.0 + 10 * B; motif(s, b, ('D4', 'F4', 'E4', 'A3', 'Bb3'), .6); s.add(b, piano('D2', .42, 11), .8); s.add(b + 3.5 * B, piano('G2', .36, 10), .7); s.add(b + 4 * B, cello('D3', 10.5, .16, 'C#3'))
    b += 12 * B; motif(s, b, ('D4', 'F4', 'G4', 'E4', 'A4'), .68, when=(0, 1, 2, 3.5, 5)); s.add(b, piano('Bb1', .46, 12), .85); s.add(b, piano('F3', .3, 9), .6); s.add(b + 5 * B, piano('A1', .42, 12), .8); s.add(b + 1 * B, cello('F3', 9, .2, 'E3')); s.add(b + 7.5 * B, cello('A2', 10, .2)); s.add(b + 8 * B, piano('C#4', .4, 9), .9); s.add(b + 9 * B, piano('E4', .34, 9), .8)
    b += 14 * B; motif(s, b, ('D4', 'F4', 'E4', 'A3', 'G#3'), .58); s.add(b, piano('D2', .4, 11), .8); s.add(b + 3.5 * B, piano('F2', .34, 11), .7); s.add(b + 4.5 * B, cello('D3', 9, .15, 'C3'))   # one note is wrong, and stays wrong
    b += 13 * B; motif(s, b, ('D4', 'F4', 'E4', 'A3', 'C#4'), .46, when=(0, 1.1, 2.3, 4.1, 7)); s.add(b + 7 * B, piano('A1', .22, 11), .6)
    write(room(s.x, 4.6, .55, 2600)[:int(108 * SR)], 'theme_main_1', -5)
def broken():
    s = Score(19); s.add(0, air(18, 'C#1', .05)); motif(s, .6, ('D4', 'F4', 'E4', 'G#3', 'C#4'), .46, when=(0, 1.25, 2.1, 4.3, 7.8), bend=(-14, 9, -31, 22, -38)); s.add(.6 + 4.4 * B, piano('A3', .2, 7, 41, 1), .6); s.add(3.8, cello('D3', 11, .07, 'C#3', 24))
    x = room(s.x, 5, .9, 1500); t = np.arange(len(x)) / SR; w = (np.sin(2 * np.pi * .61 * t) * .0011 + np.sin(2 * np.pi * .17 * t) * .004) * SR; i = np.clip(np.arange(len(x)) + w, 0, len(x) - 2); j = i.astype(int); f = (i - j)[:, None]; x = x[j] * (1 - f) + x[j + 1] * f   # a worn tape of it
    write(lowpass(x, 2300), 'theme_broken_1', -9)
def close():
    s = Score(24); motif(s, .4, ('D4', 'F4', 'E4', 'A3', 'D3'), .5, when=(0, 1.1, 2.3, 4, 7)); s.add(.4 + 4 * B, cello('A2', 12, .2, 'D2')); s.add(.4 + 7 * B, piano('D2', .34, 11), .8); write(room(s.x, 5, .6, 2400), 'theme_close_1', -6)
if __name__ == '__main__': main(); broken(); close()

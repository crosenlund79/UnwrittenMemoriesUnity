"""Recovers the Godot prototype's audio library: transcodes to Ogg, sorts into folders, writes a measured catalogue.
usage: python import_legacy_audio.py <HorrorHospital clone> <project>"""
import sys, os, re, glob, csv, subprocess, concurrent.futures as cf
src, proj = sys.argv[1]+'/assets/audio', sys.argv[2]; out = proj+'/Assets/Audio/Legacy'
def folder(n):
    if n.startswith('vo_') or n.startswith('claire_darkness') or n.startswith('claire_proj'): return 'Voice'
    if n.startswith('claire_') or n.startswith('player_'): return 'Body'
    if n.startswith('mus_') or 'music_loop' in n: return 'Music'
    if n.startswith(('amb_', 'rain_', 'wind', 'thunder', 'drip', 'bulb_hum', 'power_hum', 'carnival_ambience', 'bsm_')): return 'Ambience'
    if n.startswith(('footstep', 'm6_bare')): return 'Footsteps'
    if n.startswith(('door_', 'elev_', 'lr_knock')): return 'Doors'
    return 'Effects'
jobs = []
for f in glob.glob(src+'/*.ogg')+glob.glob(src+'/_inbox/*.wav')+glob.glob(src+'/_inbox/*.mp3')+glob.glob(src+'/_inbox/carnival/*.wav')+glob.glob(src+'/_inbox/Theme/*.mp3')+glob.glob(src+'/_inbox/OtherPresence/Horror_Voice_Processed/0[123]*/*.wav'):
    n = os.path.splitext(os.path.basename(f))[0].replace('template_', ''); n = re.sub(r' - .*', '', n)
    if 'OtherPresence' in f: n = 'presence_'+n[3:].lower()
    d = folder(n) if 'OtherPresence' not in f else 'Presence'; jobs.append((f, f'{out}/{d}/{n}.ogg'))
def go(j):
    f, o = j; os.makedirs(os.path.dirname(o), exist_ok=True)
    if f.endswith('.ogg'): subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', f, '-vn', '-c', 'copy', o], check=True)
    else:      # the delivered takes range from -55 to -13 LUFS: bring peaks to -3 dBFS (at most +32 dB)
        pk = float(re.findall(r'max_volume: ([-\d.]+)', subprocess.run(['ffmpeg', '-hide_banner', '-i', f, '-af', 'volumedetect', '-f', 'null', '-'], capture_output=True, text=True).stderr)[-1])
        subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', f, '-vn', '-map_metadata', '-1', '-af', f'volume={min(32, -3-pk)}dB', '-c:a', 'libvorbis', '-q:a', '7', o], check=True)
    r = subprocess.run(['ffmpeg', '-hide_banner', '-i', o, '-af', 'ebur128=framelog=quiet,volumedetect', '-f', 'null', '-'], capture_output=True, text=True).stderr
    g = lambda p, d='': (re.findall(p, r) or [d])[-1]
    h, m, s = g(r'Duration: (\d+:\d+:[\d.]+)', '0:0:0').split(':')
    return [os.path.relpath(o, proj).replace('\\', '/'), round(int(h)*3600+int(m)*60+float(s), 2), 'stereo' if 'stereo' in r else 'mono', g(r'max_volume: ([-\d.]+)'), g(r'mean_volume: ([-\d.]+)'), g(r'I:\s+([-\d.]+) LUFS'), os.path.relpath(f, sys.argv[1]).replace('\\', '/')]
with cf.ThreadPoolExecutor(12) as ex: rows = sorted(ex.map(go, jobs))
os.makedirs(proj+'/Docs', exist_ok=True)
with open(proj+'/Docs/audio_catalogue.csv', 'w', newline='') as f: w = csv.writer(f); w.writerow('file,seconds,channels,peak_db,mean_db,lufs,legacy_source'.split(',')); w.writerows(rows)
print(len(rows), 'clips')

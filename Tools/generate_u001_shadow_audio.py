"""U001 scope expansion, Shadows of Death: detector, shadow and encounter sounds from ElevenLabs (the project's existing account).
Key from ELEVENLABS_API_KEY, never printed. Same cache (Tools/audio_raw/u001) and manifest (Docs/audio_u001_manifest.csv) as
generate_u001_audio.py: nothing is requested twice. Unity's AudioPrep (Unwritten Memories > Audio > Prepare U001 takes) makes the clips.
usage: python generate_u001_shadow_audio.py [credit cap for this run, default 3000]"""
import sys, os, json, csv, time, urllib.request, urllib.error
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__))); RAW = os.path.join(ROOT, 'Tools', 'audio_raw', 'u001'); MAN = os.path.join(ROOT, 'Docs', 'audio_u001_manifest.csv')
CAP = int(sys.argv[1]) if len(sys.argv) > 1 else 3000; os.makedirs(RAW, exist_ok=True)
K = os.environ['ELEVENLABS_API_KEY']; API = 'https://api.elevenlabs.io/v1'
CLAIRE = 'zwXJekcXXhKWo2NhxDc5'; HOARSE = 'N2lVS1w4EtoT3dr4eOWO'   # Claire: the established voice. Hoarse: premade "Callum", already used for the clown.
def call(path, body):
    r = urllib.request.Request(API + path, data=json.dumps(body).encode(), headers={'xi-api-key': K, 'Content-Type': 'application/json'})
    for wait in (15, 45, 90, None):
        try:
            with urllib.request.urlopen(r, timeout=240) as resp: return resp.read(), int(resp.headers.get('character-cost') or 0)
        except urllib.error.HTTPError as e:
            if e.code != 429 or wait is None: raise
            print('429, waiting', wait); time.sleep(wait)
def used(): return json.loads(urllib.request.urlopen(urllib.request.Request(API + '/user/subscription', headers={'xi-api-key': K}), timeout=60).read())['character_count']

DRY = ' Close-mic, dry, no reverb, no music.'
SFX = {
 # the detector: reassuring when quiet, frightening when busy. Never a music cue.
 'det_ping': (.6, False, 3, 'A single soft electronic sonar ping from a small handheld scanner, a clean low sine tone with a short decay, subtle analogue warmth.' + DRY),
 'det_chirp': (.5, False, 3, 'A short bright electronic return blip from a handheld motion scanner, two very quick rising tones.' + DRY),
 'det_trill': (2, False, 2, 'A rapid urgent electronic warbling trill from a small handheld proximity detector, fast pulsing alarm tone.' + DRY),
 'det_tick': (.5, False, 2, 'A very quiet gentle electronic tick from a small handheld device, soft and calm.' + DRY),
 'det_raise': (1, False, 2, 'A small handheld electronic device lifted up, rubber grip and fabric strap handling, a soft plastic click of a switch.' + DRY),
 'det_lower': (1, False, 1, 'A small handheld electronic device lowered and let hang, rubber grip handling and a strap rustle.' + DRY),
 'det_power_on': (1.5, False, 1, 'A small old electronic device switching on, a click, a faint rising whine and one soft startup beep.' + DRY),
 'det_static': (2, False, 3, 'A short burst of harsh electronic static and garbled distorted beeping from a tiny handheld speaker, malfunctioning.' + DRY),
 'det_ghost': (2.5, False, 2, 'Slowed down distorted electronic beeps pitching downward and smearing, a small scanner malfunctioning eerily.' + DRY),
 'det_hum_loop': (8, True, 1, 'The faint steady electrical hum and quiet high whine of a small handheld electronic scanner held close to the ear, soft.' + DRY),
 # the shadows
 'shadow_crawl': (2, False, 4, 'Something crawling quickly across a plaster wall, dry scraping of fingers and knuckles, soft irregular thumps, an unnatural rhythm.' + DRY),
 'shadow_ceiling': (2, False, 3, 'Rapid skittering on a ceiling directly above, quick light taps and scrapes of something running upside down on all fours.' + DRY),
 'shadow_leaves': (2, False, 3, 'Something scrambling fast on all fours through dry leaves and undergrowth on a forest floor, twigs snapping.' + DRY),
 'shadow_joint': (1.5, False, 4, 'Bones and joints cracking and popping as a body contorts slowly, close and disturbing.' + DRY),
 'shadow_bend': (2, False, 2, 'A slow stretching creak of sinew and cracking knuckles, something bending the wrong way.' + DRY),
 'shadow_slide': (2, False, 3, 'A soft dry slide of something like skin dragging slowly along a wall, a long hush.' + DRY),
 'shadow_step': (.8, False, 4, 'A single soft bare footstep placed very slowly and deliberately on a hard floor, close.' + DRY),
 'shadow_knock': (2, False, 2, 'A single dry knuckle tapping three times, slowly, on a wooden door.' + DRY),
 'shadow_click': (2, False, 3, 'Slow dry clicking from deep in a throat, like a large insect clicking in the dark.' + DRY),
 'shadow_breath': (3, False, 3, 'A slow rasping inhuman breath very close to the listener, hollow and dry, almost a whisper.' + DRY),
 'shadow_whisper': (3, False, 4, 'A raspy hollow voice whispering unintelligible words right beside the listener\'s ear, urgent and intimate.' + DRY),
 'shadow_whispers_many': (5, False, 2, 'Many hushed voices whispering over each other from all around, overlapping, unintelligible, building.' + DRY),
 'shadow_rush': (1.5, False, 3, 'A sudden violent rushing whoosh of something lunging at the listener at great speed, a rising breathy roar that cuts off abruptly.' + DRY),
 'shadow_dissolve': (3, False, 3, 'A dark granular hiss dispersing like ash and smoke, fine crackling grains fading into silence.' + DRY),
 'blackout_hit': (3, False, 2, 'A deep sudden muffled low thud like a blow to the head, followed by a dull fading ring.' + DRY),
 'shadow_presence_loop': (15, True, 1, 'A very low sub bass pressure drone with a faint breathing texture and distant indistinct murmurs, dread, no music.'),
 'silence_ring_loop': (10, True, 1, 'A thin high tinnitus ringing in the ears in total silence, with a faint slow heartbeat thump underneath.'),
}
VOICE = {
 'vo_claire_ceiling': (CLAIRE, '[whispering, frightened] Something\'s on the ceiling.'),
 'vo_claire_not_there': (CLAIRE, '[shaky whisper] It\'s not there. It\'s not there.'),
 'vo_claire_dont_turn': (CLAIRE, '[terrified, barely audible] Don\'t turn around.'),
 'vo_claire_where_am_i': (CLAIRE, '[confused, breathless] Where... where am I?'),
 'vo_claire_so_quiet': (CLAIRE, '[whispers, uneasy] Why is it so quiet?'),
 'vo_shadow_claire': (HOARSE, '[slow raspy whisper] Claire...'),
 'vo_shadow_who': (HOARSE, '[very quiet raspy whisper] Who are you?'),
}
def log(row):
    new = not os.path.exists(MAN)
    with open(MAN, 'a', newline='', encoding='utf-8') as f:
        w = csv.writer(f)
        if new: w.writerow(['file', 'kind', 'voice_id', 'model', 'seconds', 'loop', 'credits', 'prompt'])
        w.writerow(row)
start = used(); spent = 0; print('account usage at start', start)
for n, (voice, text) in VOICE.items():
    for k in (1, 2):
        f = f'{n}_{k}.mp3'
        if os.path.exists(os.path.join(RAW, f)): continue
        if spent > CAP: print('CAP'); break
        try: data, cost = call(f'/text-to-speech/{voice}?output_format=mp3_44100_192', dict(text=text, model_id='eleven_v3', voice_settings=dict(stability=.5)))
        except urllib.error.HTTPError as e: print(n, e.code, e.read()[:200]); continue
        open(os.path.join(RAW, f), 'wb').write(data); spent += cost; log([f, 'tts', voice, 'eleven_v3', '', '', cost, text]); print(f, cost)
for n, (s, loop, takes, p) in SFX.items():
    for k in range(1, takes + 1):
        f = f'{n}_{k}.mp3'
        if os.path.exists(os.path.join(RAW, f)): continue
        if spent > CAP: print('CAP'); break
        try: data, cost = call('/sound-generation?output_format=mp3_44100_192', dict(text=p[:450], duration_seconds=max(s, .5), loop=loop, prompt_influence=.55, model_id='eleven_text_to_sound_v2'))
        except urllib.error.HTTPError as e: print(n, e.code, e.read()[:200]); continue
        open(os.path.join(RAW, f), 'wb').write(data); spent += cost; log([f, 'sfx', '', 'eleven_text_to_sound_v2', s, loop, cost, p]); print(f, cost)
end = used(); print('spent this run (headers)', spent, '| account delta', end - start, '| account usage now', end)

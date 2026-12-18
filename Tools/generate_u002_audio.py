"""U002, The Unwritten Life: Claire's lines for chapter one, the family that calls from the garden, the typewriter, Sunday's afternoon and the white
where nothing has been written. ElevenLabs, the project's existing account. Key from ELEVENLABS_API_KEY, never printed.
Cache Tools/audio_raw/u002, manifest Docs/audio_u002_manifest.csv: nothing is requested twice. Unity: Unwritten Memories > Audio > Prepare U002 takes.
usage: python generate_u002_audio.py [credit cap for this run, default 4000]"""
import sys, os, json, csv, time, urllib.request, urllib.error
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__))); RAW = os.path.join(ROOT, 'Tools', 'audio_raw', 'u002'); MAN = os.path.join(ROOT, 'Docs', 'audio_u002_manifest.csv')
CAP = int(sys.argv[1]) if len(sys.argv) > 1 else 4000; os.makedirs(RAW, exist_ok=True)
K = os.environ['ELEVENLABS_API_KEY']; API = 'https://api.elevenlabs.io/v1'
CLAIRE = 'zwXJekcXXhKWo2NhxDc5'          # the established voice
MUM = 'EXAVITQu4vr4xnSDxMaL'; DAD = 'JBFqnCBsd6RMkjVDRZzb'   # premade library voices: a warm woman, a warm older man. Nobody real.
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
VOICE = {   # name: (voice, takes, text)
 'vo_u2_mirror': (CLAIRE, 2, '[unsettled, quiet] That\'s... what I said. In the mirror. Word for word.'),
 'vo_u2_notes': (CLAIRE, 1, '[uncertain, half to herself] My notes. For the book... Aren\'t they?'),
 'vo_u2_device': (CLAIRE, 1, '[uneasy, quiet] I\'ve always carried it. ...Haven\'t I?'),
 'vo_u2_sunday_home': (CLAIRE, 2, '[warm, wistful, softly] Sunday. It always smelled like this on Sundays.'),
 'vo_u2_photo_family': (CLAIRE, 2, '[softly, aching] I know them. I love them. I just... can\'t see their faces.'),
 'vo_u2_card': (CLAIRE, 1, '[puzzled, gentle] They never signed it. ...Or nobody finished it.'),
 'vo_u2_edge': (CLAIRE, 2, '[breathless, small voice] It just... stops. There\'s nothing there.'),
 'vo_u2_sunday_changed': (CLAIRE, 1, '[uneasy, quiet] This isn\'t how it was. ...Is it?'),
 'vo_u2_candles': (CLAIRE, 1, '[quiet, hurt] Someone lit the candles. ...Someone.'),
 'vo_u2_start_again': (CLAIRE, 1, '[shaken whisper] Start again. ...How many times?'),
 'vo_u2_not_decided': (CLAIRE, 2, '[frightened, very quiet] "I have not decided." ...Who is "I"?'),
 'vo_u2_in_case': (CLAIRE, 1, '[tired, bitter] In case. In case of what?'),
 'vo_u2_him': (CLAIRE, 1, '[tender, confused] We were happy here. I remember being happy. I don\'t remember him.'),
 'vo_u2_not_yet': (CLAIRE, 1, '[quiet, unsettled] Not locked. There\'s just... nothing behind it yet.'),
 'vo_u2_home': (CLAIRE, 1, '[relieved sigh] Home. ...At least this is still home.'),
 'vo_u2_never_locked': (CLAIRE, 1, '[confused] It\'s never locked.'),
 'vo_u2_outside': (CLAIRE, 1, '[uneasy, quiet] There\'s nothing out there any more.'),
 'vo_u2_rooms_change': (CLAIRE, 1, '[unsettled] The rooms keep... changing.'),
 'vo_u2_go_home': (CLAIRE, 1, '[nervous, determined] I need to go home. Something\'s waiting at the desk.'),
 'vo_u2_typewriter': (CLAIRE, 2, '[stunned whisper] That\'s me. ...I\'m the one being written.'),
 'vo_u2_read_ahead': (CLAIRE, 2, '[quiet resolve, steadying her breath] Then I\'ll read ahead.'),
 'vo_u2_said_i_would': (CLAIRE, 1, '[breathing hard, frightened] It said I would come here.'),
 'vo_mum_outside': (MUM, 2, '[warm, calling from across a garden] Claire! Come outside, love, we\'re all waiting for you!'),
 'vo_dad_candles': (DAD, 2, '[cheerful, calling from outside] Birthday girl! These candles won\'t wait forever!'),
 'vo_mum_clara': (MUM, 2, '[calling, warm, then unsure] Clare! ...Clara? Sweetheart, come outside.'),
}
SFX = {     # name: (seconds, loop, takes, prompt)
 'typewriter_keys': (4, False, 3, 'Steady confident typing on an old manual typewriter, heavy metallic key strikes at a natural rhythm.' + DRY),
 'typewriter_bell': (2.5, False, 2, 'An old manual typewriter margin bell ding followed by the carriage return lever pushed and the carriage sliding back with a ratchet.' + DRY),
 'typewriter_key': (.6, False, 3, 'A single heavy key strike on an old manual typewriter.' + DRY),
 'pencil_strike': (1.5, False, 3, 'A pencil scratching quickly back and forth across paper, crossing out a line of handwriting.' + DRY),
 'photo_take': (1, False, 2, 'Picking up a small old photograph from a wooden table, a soft card rustle.' + DRY),
 'party_murmur': (6, False, 2, 'Distant muffled cheerful family voices and gentle laughter from outside in a garden, words unintelligible, warm and fond.'),
 'void_whiteout': (2.5, False, 2, 'A soft rising airy swell into bright silence, like a breath held, ending in a gentle flutter of paper.'),
 'sunday_garden_loop': (22, True, 1, 'A peaceful summer afternoon in a suburban garden: birdsong, a distant lawnmower, light breeze through leaves, children playing very far away.'),
 'sunday_room_loop': (16, True, 1, 'A quiet warm living room on a summer afternoon, a clock ticking softly, a gentle breeze through an open garden door, birds outside.'),
 'radio_waltz_loop': (22, True, 1, 'A small old valve radio across a room playing a gentle nostalgic 1950s instrumental waltz with strings and piano, lo-fi, faint crackle.'),
 'void_loop': (16, True, 1, 'An empty white silence: a very soft airy hush like wind moving over paper, faint distant pages turning, a barely audible high tone.'),
 'end_chord': (7, False, 1, 'A single soft melancholic piano chord with a gentle swell of strings underneath, slowly fading into silence.'),
}
def log(row):
    new = not os.path.exists(MAN)
    with open(MAN, 'a', newline='', encoding='utf-8') as f:
        w = csv.writer(f)
        if new: w.writerow(['file', 'kind', 'voice_id', 'model', 'seconds', 'loop', 'credits', 'prompt'])
        w.writerow(row)
start = used(); spent = 0; print('account usage at start', start)
for n, (voice, takes, text) in VOICE.items():
    for k in range(1, takes + 1):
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

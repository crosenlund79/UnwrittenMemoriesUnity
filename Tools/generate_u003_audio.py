"""U003/U004, the cabin haunting: the family's voices and the sounds of a winter house. ElevenLabs, the project's existing account.
Key from ELEVENLABS_API_KEY, never printed. Lines: Assets/Resources/Dialogue.txt (the game reads its subtitles from the same file). Takes are cached in Tools/audio_raw/u003, manifest Docs/audio_u003_manifest.csv: nothing is requested twice.
The voice ids live only here; the game addresses lines by id. Next step: python Tools/prepare_u003_audio.py
usage: python generate_u003_audio.py voice|sfx|music|test [credit cap for this run, default 6000]"""
import sys, os, json, csv, time, threading, urllib.request, urllib.error, concurrent.futures as cf
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__))); RAW = os.path.join(ROOT, 'Tools', 'audio_raw', 'u003'); MAN = os.path.join(ROOT, 'Docs', 'audio_u003_manifest.csv')
MODE = sys.argv[1]; CAP = int(sys.argv[2]) if len(sys.argv) > 2 else 6000; os.makedirs(RAW, exist_ok=True)
K = os.environ['ELEVENLABS_API_KEY']; API = 'https://api.elevenlabs.io/v1'
VOICES = {'c': 'zwXJekcXXhKWo2NhxDc5', 'd': 'nL9QAA04HcMzDcJGoAyN', 'e': 'rYEwTT6Fkd9hp6h3uz0H'}
DRY = ' Close-mic, dry, no reverb, no music.'
SFX = {     # name: (seconds, loop, takes, prompt)
 'step_snow': (.7, False, 6, 'One single footstep of a boot pressing into cold dry deep snow, crisp squeaky crunch.' + DRY),
 'step_snow_man': (.8, False, 5, 'One single heavy slow footstep of a large man in winter boots in cold squeaky snow, deep crunch.' + DRY),
 'step_man': (.6, False, 6, 'One single footstep of an adult man in thick wool slippers on an old wooden cabin floor, soft low thud with a faint board creak.' + DRY),
 'step_child': (.5, False, 5, 'One single light quick footstep of a small child in socks on a wooden floor, soft pat.' + DRY),
 'stair': (.8, False, 5, 'One single footstep on an old wooden staircase, the tread creaks under the weight.' + DRY),
 'step_above_slow': (1.2, False, 5, 'One single slow heavy bare footstep on floorboards in the room above, heard from below through a wooden ceiling, low dull thud and a long strained creak.'),
 'child_run_above': (3, False, 2, 'Light quick footsteps of a small child running across the floor of the room above, heard from below through a wooden ceiling, muffled.'),
 'plate_down': (.8, False, 3, 'A ceramic plate set down gently on a wooden table.' + DRY),
 'cutlery': (1.5, False, 4, 'A knife and fork touching a ceramic plate during a quiet breakfast, small scrape.' + DRY),
 'mug_down': (.6, False, 3, 'A ceramic coffee mug set down on a wooden table.' + DRY),
 'pour': (3, False, 2, 'Hot coffee poured from a pot into a ceramic mug.' + DRY),
 'kettle_boil': (9, False, 1, 'An electric kettle heating up, rumbling towards the boil, then clicking off.' + DRY),
 'chair_scrape': (1, False, 4, 'A wooden chair pulled out across a wooden floor, short scrape.' + DRY),
 'dishes': (5, False, 3, 'Washing up by hand in a kitchen sink, water swishing, plates and cups clinking quietly.' + DRY),
 'stove_door': (1.5, False, 2, 'Small cast iron wood stove door opening with a squeak.' + DRY),
 'stove_close': (1, False, 2, 'Small cast iron wood stove door shut with a clank and latched.' + DRY),
 'log_in': (2, False, 3, 'A dry log pushed into a wood burning stove, sparks and a fresh crackle.' + DRY),
 'chop': (1.2, False, 4, 'An axe splitting one log on a chopping block in a cold wooden garage, sharp crack, two halves falling.'),
 'logs_stack': (3, False, 2, 'Firewood picked up and stacked in the arms, dry logs knocking together.' + DRY),
 'tools': (3, False, 4, 'Someone quietly moving hand tools about on a wooden workbench, metal clinks, a drawer.' + DRY),
 'sit_down': (1.5, False, 2, 'An adult sits down heavily into an old sofa, cloth and springs.' + DRY),
 'bed_creak': (2, False, 2, 'An adult lies down on an old wooden bed, mattress and frame creak.' + DRY),
 'page_turn': (1, False, 3, 'A single page of a newspaper turned slowly.' + DRY),
 'crayon': (3, False, 3, 'A child drawing with a wax crayon on paper, short scribbling strokes.' + DRY),
 'beep': (.5, False, 1, 'One single short soft microwave oven button beep.' + DRY),
 'clock_glitch': (3, False, 3, 'A small electronic display malfunctioning, thin electrical buzzing, stuttering crackle and a warbling high whine, quiet.' + DRY),
 'bulb_on': (1, False, 2, 'An old filament light bulb flickering on, faint tink of hot glass and a short electrical buzz.' + DRY),
 'pass_through': (2.5, False, 3, 'A sudden cold breath of air sweeping past very close, hollow and soft, like a draught through a body, fading away.'),
 'ice_boom': (6, False, 4, 'Frozen lake ice cracking and singing at night, deep distant boom with long eerie pinging echoes across the ice.'),
 'ice_tick': (2, False, 3, 'Thin lake ice creaking and ticking close by in bitter cold.'),
 'snow_fall': (2.5, False, 3, 'A heavy load of snow slides off a fir branch and lands softly, branch springs back, quiet forest at night.'),
 'trunk_crack': (1.5, False, 3, 'A tree trunk cracking sharply in extreme frost, one distant snap echoing in a silent winter forest.'),
 'house_frost': (2, False, 4, 'An old log cabin timber contracts in the cold, single dull wooden crack and a settling creak, heard from inside.'),
 'roof_snow': (4, False, 2, 'Snow sliding slowly down a cabin roof, heard from inside, long soft rumble ending in a thump.'),
 'dread_swell': (7, False, 3, 'A very low soft sub-bass swell slowly rising and dissolving, barely audible dread, no melody, no impact.'),
 'room_gone': (3, False, 2, 'Sudden drop into pressure and silence, air sucked out of a room, then one faint wooden creak.'),
 'sniff': (1.5, False, 2, 'A man sniffs and breathes out shakily, alone, trying to compose himself.' + DRY),
 'winter_forest_loop': (28, True, 1, 'Arctic winter night in a deep snow covered spruce forest, very quiet, faint cold wind moving high through heavy branches, occasional soft creak of trunks, no birds, no insects.'),
 'forest_deep_loop': (26, True, 1, 'Deep inside a silent foggy winter forest at night, oppressive muffled stillness, low hollow wind tone, a distant almost human moan of wind between trunks.'),
 'house_night_loop': (26, True, 1, 'Interior of an old log cabin on a winter night, muffled wind outside thick walls, very faint timber ticks, warm still air, no clock, no fire.'),
 'loft_loop': (24, True, 1, 'Inside a cold attic under a snow covered roof, wind moving along the roof boards, hollow, thin draught whistling faintly.'),
 'garage_loop': (20, True, 1, 'Inside a cold unheated wooden garage in winter, wind pressing at the boards, loose sheet metal ticking faintly, hollow.'),
 'draught_loop': (12, True, 1, 'A thin cold draught breathing from a gap under a wooden door, slow and irregular, hollow space behind it.'),
 'open_water_loop': (20, True, 1, 'Dark open water moving slowly against the edge of lake ice at night, quiet slaps and gurgles under the ice.'),
 'bulb_hum_loop': (8, True, 1, 'Very faint electrical hum of an old light bulb, close.'),
 'menu_loop': (28, True, 1, 'Extremely quiet dark ambient bed for a winter horror game, low bowed metal and distant breath like wind, sparse, sorrowful, no rhythm, no melody.'),
 'end_tone': (12, False, 2, 'One lonely soft felt piano note answered by a low bowed cello harmonic that slowly fades into winter wind, sorrowful, unresolved.'),
}
SFX.update({     # U004-R1: what waits in the trees
 'shadow_groan': (5, False, 3, 'A deep layered inhuman groan rising from under the ground, many low strained throats and bending timber, slow, close, no words.' + DRY),
 'shadow_seize': (3, False, 1, 'Something soft and heavy rushes in across snow from all sides and tightens, cloth and breath and a low choking rumble, then a dull thump.' + DRY),
 'snow_drag': (7, False, 1, 'A body dragged down into deep snow, heavy compressing crunches, muffled scraping that closes over and goes silent.' + DRY),
 'snow_gust': (6, False, 2, 'A sudden dense gust of wind driving fine dry snow through a spruce forest at night, swelling and then dying away.'),
})
SFX.update({     # U004-R2: the illusion of home (owner cap 4,000 credits)
 'dog_bark': (5, False, 3, 'A large aggressive guard dog barking furiously and snarling at close range inside a small wooden garage, fast loud vicious barks, growls between them, ending abruptly on a last bark.' + DRY),
 'door_slam': (1.5, False, 3, 'A heavy wooden door violently slammed shut, a loud wood impact, the latch and the iron hinges rattling, the frame shuddering.' + DRY),
 'door_knock': (1.2, False, 3, 'Three sudden violently loud pounding knocks of a fist on the other side of a closed solid wooden interior door, the door rattling in its frame.' + DRY),
 'door_latch': (.6, False, 3, 'The metal latch of an old wooden door clicking open, a small sharp clack.' + DRY),
 'door_strain': (2, False, 3, 'Old iron hinges of a heavy wooden door slowly straining and groaning under weight, long creak of wood.' + DRY),
 'door_bump': (.8, False, 2, 'A wooden door swinging and bumping softly against a piece of furniture and stopping, a dull knock.' + DRY),
 'stomp_above': (1.2, False, 4, 'One single very heavy angry stomp of a large person on old wooden floorboards in the room above, heard from below through a timber ceiling: a deep booming thud, the boards and ceiling beams resonating and creaking, dust rattling.'),
 'step_above_light': (.8, False, 4, 'One single light soft footstep on floorboards in the room above, heard from below through a wooden ceiling, faint muffled tap and a tiny creak.'),
 'snowman_howl': (4, False, 3, 'A terrifying inhuman howl, deep and hoarse, rising into a ragged shriek, like wind through a hollow throat, cold and furious, close.' + DRY),
 'snow_burst': (3, False, 3, 'An explosion of packed snow bursting apart violently, a heavy whump then a hissing blast of icy powder rushing past, fine crystals scattering.' + DRY),
 'snow_roll': (6, False, 2, 'A huge heavy mass of snow rolling and grinding fast over deep snow behind someone, compacting crunch, rumbling, relentless, getting closer.' + DRY),
 'whispers_behind': (5, False, 3, 'Several faint overlapping human whispers very close behind the listener\'s head, urgent, breathy, unintelligible words, unsettling, quiet, no music.' + DRY),
 'flies_loop': (8, True, 2, 'A few house flies buzzing around a plate of old food in a quiet room, intermittent close buzzing that comes and goes, loopable.' + DRY),
 'lantern_on': (1.5, False, 2, 'Opening the small glass door of an old candle lantern, a match struck and flaring, the wick catching with a soft breath of flame.' + DRY),
 'lantern_off': (1, False, 2, 'A candle in a lantern being blown out with one soft breath and the small metal door of the lantern clicking shut.' + DRY),
 'pencil': (1.5, False, 3, 'A pencil writing quickly on paper in a notebook, a few short scratchy strokes.' + DRY),
 'journal_open': (1, False, 2, 'A small worn leather notebook being opened, soft creak of the spine and pages flapping.' + DRY),
 'shadow_pass': (6, False, 3, 'A slow deep layered groan passing underneath a wooden floor and through the walls of a house, timber straining, a cold breathy moan moving past and fading, no words.'),
 'cloth_brush': (.8, False, 3, 'A hanging towel or curtain softly brushed aside by someone passing, gentle fabric rustle.' + DRY),
})
# One piece, one motif. The quiet in-game version is cut from the same recording by prepare_u003_audio.py.
MUSIC = {'theme_main': (96000, 'Original main theme for a melancholic Scandinavian psychological horror game. Very slow, 50 bpm, D minor. A sparse, memorable five-note motif on an old felt upright piano, D, F, E, A, then a long unresolved C sharp, played alone with long silences between phrases, returning three times with one note changed. From the second phrase a distant solo cello answers with slow bowed long tones. Underneath, an uneasy low ambient drone and faint bowed metal. Intimate, cold, grieving, restrained. No drums, no choir, no big crescendo, no jump scare. Begins with the bare piano motif and ends on the bare piano motif dying into silence. Instrumental only.')}
lock = threading.Lock(); spent = 0
def call(path, body):
    r = urllib.request.Request(API + path, data=json.dumps(body).encode(), headers={'xi-api-key': K, 'Content-Type': 'application/json'})
    for wait in (5, 15, 45, None):
        try:
            with urllib.request.urlopen(r, timeout=240) as resp: return resp.read(), int(resp.headers.get('character-cost') or 0)
        except urllib.error.HTTPError as e:
            if e.code != 429 or wait is None: raise
            time.sleep(wait)
def used(): return json.loads(urllib.request.urlopen(urllib.request.Request(API + '/user/subscription', headers={'xi-api-key': K}), timeout=60).read())['character_count']
def one(job):
    global spent; f, path, body, row = job
    if os.path.exists(os.path.join(RAW, f)): return
    with lock:
        if spent > CAP: print('CAP', f); return
    try: data, cost = call(path, body)
    except urllib.error.HTTPError as e: print(f, e.code, e.read()[:300]); return
    with lock:
        open(os.path.join(RAW, f), 'wb').write(data); spent += cost; new = not os.path.exists(MAN)
        with open(MAN, 'a', newline='', encoding='utf-8') as h:
            w = csv.writer(h)
            if new: w.writerow(['file', 'kind', 'voice_id', 'model', 'seconds', 'loop', 'credits', 'prompt'])
            w.writerow([f, *row[:5], cost, row[5]])
jobs = []
if MODE in ('voice', 'test'):
    for line in open(os.path.join(ROOT, 'Assets', 'Resources', 'Dialogue.txt'), encoding='utf-8'):
        if line.startswith('#') or not line.strip(): continue
        i, takes, sub, perf = line.rstrip('\n').split('|'); v = VOICES[i[0]]; text = perf or sub
        if MODE == 'test' and i not in ('c_wake_1', 'd_hall_2', 'e_g_5'): continue
        for k in range(1, int(takes) + 1): jobs.append((f'vo_{i}_{k}.mp3', f'/text-to-speech/{v}?output_format=mp3_44100_192', dict(text=text, model_id='eleven_v3', voice_settings=dict(stability=.5)), ['tts', v, 'eleven_v3', '', '', text]))
elif MODE == 'music':
    for n, (ms, p) in MUSIC.items(): jobs.append((f'{n}_1.mp3', '/music?output_format=mp3_44100_192', dict(prompt=p, music_length_ms=ms, model_id='music_v1', force_instrumental=True), ['music', '', 'music_v1', ms // 1000, False, p]))
else:
    for n, (s, loop, takes, p) in SFX.items():
        for k in range(1, takes + 1): jobs.append((f'{n}_{k}.mp3', '/sound-generation?output_format=mp3_44100_192', dict(text=p[:450], duration_seconds=max(s, .5), loop=loop, prompt_influence=.55, model_id='eleven_text_to_sound_v2'), ['sfx', '', 'eleven_text_to_sound_v2', s, loop, p]))
start = used()
with cf.ThreadPoolExecutor(4) as ex: list(ex.map(one, jobs))
print(len(jobs), 'takes wanted; spent this run (headers)', spent, '| account', start, '->', used())

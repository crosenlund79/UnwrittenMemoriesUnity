"""Generates the recordings the legacy library lacks (ElevenLabs, the project's existing account). Key from ELEVENLABS_API_KEY.
usage: python generate_audio.py <raw dir> [credit cap]   skips files that exist; stops at the cap"""
import sys, os, json, time, urllib.request, urllib.error
raw, cap = sys.argv[1], int(sys.argv[2]) if len(sys.argv) > 2 else 8000; os.makedirs(raw, exist_ok=True)
K = os.environ['ELEVENLABS_API_KEY']; API = 'https://api.elevenlabs.io/v1'
def call(path, body=None):
    r = urllib.request.Request(API+path, data=json.dumps(body).encode() if body else None, headers={'xi-api-key': K, 'Content-Type': 'application/json'})
    for wait in (15, 45, 90, None):     # back off when the service says slow down
        try: return urllib.request.urlopen(r, timeout=180).read()
        except urllib.error.HTTPError as e:
            if e.code != 429 or wait is None: raise
            print('429, waiting', wait, e.read()[:160]); time.sleep(wait)
used = lambda: json.loads(call('/user/subscription'))['character_count']
CLAIRE = 'zwXJekcXXhKWo2NhxDc5'
VOICE = {  # established opening lines, performance tags are never shown
 'vo_claire_opening_bathroom': '[exhausted, quietly frustrated] Claire.... you have been stressed far too long ... [sighs] you look like a zombie.',
 'vo_claire_opening_not_cabin': "[quietly confused, struggling to understand] Wait... this isn't my cabin.",
 'vo_claire_map_who_is_claire': "[casually puzzled] Claire? ... Who's Claire?"}
DRY = ' Close-mic, dry, no reverb, no music, no voices.'
SFX = {  # name: (seconds, loop, prompt)
 'lake_lap_loop': (20, True, 'Small calm lake waves gently lapping against a pebble and mud shore at night, slow irregular soft water movement, no birds.'+DRY),
 'lake_pier_loop': (14, True, 'Quiet lake water slapping softly against wooden pier posts, hollow little glugs under the planks, slow and irregular.'+DRY),
 'wind_conifers_loop': (22, True, 'Soft night wind moving through tall fir trees, gentle swelling hiss of needles, distant and natural, no birds, no howling, no music.'),
 'branches_creak': (8, False, 'A tall fir tree trunk creaking slowly in light wind, two separate quiet wooden groans.'+DRY),
 'twig_snap': (4, False, 'A few small dry twigs cracking under something on a forest floor, then silence.'+DRY),
 'loon_far': (6, False, 'A single lonely loon call far away across a lake at night, natural, distant.'),
 'owl_far': (5, False, 'A single tawny owl hooting once far away in a forest at night, natural, distant.'),
 'steps_forest': (12, False, 'Single slow footsteps of one person in boots on a damp forest floor with fir needles and leaves, each step clearly separated by silence.'+DRY),
 'steps_wood': (12, False, 'Single slow footsteps of one person in soft boots on old wooden floorboards indoors, each step clearly separated by silence, faint board creak.'+DRY),
 'steps_pebble': (12, False, 'Single slow footsteps of one person in boots on wet pebbles and gravel, each step clearly separated by silence.'+DRY),
 'steps_rug': (12, False, 'Single slow very soft footsteps of one person on a thick wool rug over floorboards, each step clearly separated by silence.'+DRY),
 'steps_grit': (12, False, 'Single slow footsteps of one person in boots on an old linoleum floor scattered with plaster grit, each step clearly separated by silence.'+DRY),
 'stove_fire_loop': (18, True, 'A small wood fire burning inside a closed cast iron stove, muffled low flutter and occasional soft crackle.'+DRY),
 'clock_tick_loop': (10, True, 'An old wind-up mantel clock ticking steadily and quietly.'+DRY),
 'fluorescent_loop': (12, True, 'An old failing fluorescent tube light buzzing with a thin uneven electrical hum and faint ballast rattle.'+DRY),
 'fluorescent_ticks': (6, False, 'A fluorescent tube trying to start: irregular glassy ticks and pings with short electric buzzes.'+DRY),
 'trolley_roll': (12, False, 'An old metal hospital trolley rolling slowly along a hard floor, one squeaking wheel, loose metal tray trembling.'+DRY),
 'trolley_stop': (3, False, 'An old metal hospital trolley comes to rest: the wheel squeaks once, a metal tray rattles and settles.'+DRY),
 'tap_drip': (12, False, 'Single water drops falling into a porcelain sink with a little standing water, each drop separated by long silence.'+DRY),
 'tap_run_loop': (10, True, 'Thin stream of water running from an old tap into a porcelain sink.'+DRY),
 'tap_squeak': (2, False, 'An old metal tap handle being turned with a short squeak.'+DRY),
 'drawer_open': (2, False, 'An old wooden drawer pulled open slowly, dry wood friction.'+DRY),
 'metal_settle': (6, False, 'A metal hospital bed frame settling: a few tiny isolated ticks and one soft spring creak.'+DRY),
 'fabric_shift': (4, False, 'Someone shifting slowly under a heavy bed sheet, soft cotton movement, then stillness.'+DRY),
 'curtain_rings': (3, False, 'A hospital curtain sliding a short way along a metal rail, small rings rattling softly.'+DRY),
 'handle_turn': (3, False, 'An old brass door handle being turned very slowly from the other side, latch strains, then slowly released.'+DRY),
 'paper_rustle': (2, False, 'A sheet of typewriter paper picked up and turned over.'+DRY),
 'light_switch': (1, False, 'An old bakelite light switch flipped once, sharp click.'+DRY),
 'sub_shift': (10, False, 'A very low slow pressure change in a large building, barely audible sub-bass swell fading to nothing, no impact, no music.')}
start = used(); print('start', start)
def have(n): return os.path.exists(f'{raw}/{n}.mp3')
for n, t in VOICE.items():
    for k in (1, 2):
        if have(f'{n}_{k}'): continue
        open(f'{raw}/{n}_{k}.mp3', 'wb').write(call(f'/text-to-speech/{CLAIRE}?output_format=mp3_44100_192', dict(text=t, model_id='eleven_v3', voice_settings=dict(stability=.5))))
print('voice cost', used()-start)
for n, (s, loop, p) in SFX.items():
    if have(n): continue
    if used()-start > cap: print('CAP'); break
    try: open(f'{raw}/{n}.mp3', 'wb').write(call('/sound-generation?output_format=mp3_44100_192', dict(text=p[:450], duration_seconds=max(s, .5), loop=loop, prompt_influence=.5, model_id='eleven_text_to_sound_v2')))
    except urllib.error.HTTPError as e: print(n, e.code, e.read()[:200])
print('total cost', used()-start)

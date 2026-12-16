"""U001 Horror Experiments: new recordings from ElevenLabs (the project's existing account). Key from ELEVENLABS_API_KEY, never printed.
usage: python generate_u001_audio.py [credit cap]
Raw takes are cached in Tools/audio_raw/u001 and never requested twice. Every request is logged to Docs/audio_u001_manifest.csv
with its prompt, voice and cost. Unity's AudioPrep (Unwritten Memories > Audio > Prepare U001) turns the takes into game clips."""
import sys, os, json, csv, time, urllib.request, urllib.error
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__))); RAW = os.path.join(ROOT, 'Tools', 'audio_raw', 'u001'); MAN = os.path.join(ROOT, 'Docs', 'audio_u001_manifest.csv')
CAP = int(sys.argv[1]) if len(sys.argv) > 1 else 13500; os.makedirs(RAW, exist_ok=True)
K = os.environ['ELEVENLABS_API_KEY']; API = 'https://api.elevenlabs.io/v1'
CLAIRE = 'zwXJekcXXhKWo2NhxDc5'; CLOWN = 'N2lVS1w4EtoT3dr4eOWO'   # Claire: the established voice. Clown: ElevenLabs premade "Callum" (hoarse), performed through v3 tags.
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
# name: (seconds, loop, takes, prompt). Rooms and distance are added in the game by Steam Audio, so one-shots are recorded dry.
SFX = {
 # 1 The Sink
 'spiders_porcelain_mass': (8, False, 2, 'Dozens of small spiders legs scrabbling and skittering rapidly across a dry porcelain sink basin, fine dry ticking and scratching, many tiny legs at once.' + DRY),
 'spiders_drain_rise': (6, False, 2, 'Many small hard legs scratching and climbing inside a narrow metal sink drain pipe, coming up from below, hollow metallic resonance, tiny clicks.' + DRY),
 'drain_gurgle': (3, False, 2, 'An old sink drain gurgling once, a deep hollow airy glug rising from the pipe below, then silence.' + DRY),
 'spider_skitter': (1.5, False, 4, 'A single large spider skittering a short quick distance across ceramic tile, tiny dry ticks of legs.' + DRY),
 'woozy_drone_loop': (12, True, 1, 'A disorienting low warbling drone with slow pitch wobble and faint high ringing in the ears, uneasy and dizzy, no melody, no music.'),
 # 2 The Carnival
 'carnival_lights_buzz_loop': (8, True, 1, 'The faint electric buzz and irregular tick of a long string of old carnival light bulbs, heard from outside through glass.'),
 'carnival_power_cut': (2.5, False, 2, 'A heavy electrical relay clunk and a distant generator winding down as fairground lights all cut out at once.'),
 'carnival_far_laugh': (4, False, 2, 'A single clown laughing far away across an empty fairground at night, thin and echoing.'),
 'clown_horn_close': (1.5, False, 2, 'A rubber bulb clown horn honked twice right next to the listener, loud, slightly out of tune, honk honk.' + DRY),
 'clown_laugh_close': (3, False, 3, 'A deranged man giggling like a clown right beside the listener, breathy, high pitched and unhinged, cut off abruptly.' + DRY),
 'mannequin_shoot_up': (1, False, 2, 'An extremely fast violent upward whoosh ending in a sharp wooden clack, something shooting straight up out of the floor.' + DRY),
 'balloon_rub': (2, False, 1, 'A rubber balloon rubbing slowly against a window pane, a long squeak.' + DRY),
 # 3 The Burn Ward
 'fire_roar_behind_loop': (12, True, 1, 'Roaring flames heard through a wall, a deep muffled whoosh and rumble of a large fire, crackling.'),
 'fire_flare': (4, False, 2, 'A sudden whoosh of fire flaring up and roaring, then dying down to crackles.' + DRY),
 'scream_under_blanket': (4, False, 3, 'A woman screaming in agony muffled under a thick heavy blanket, strangled and smothered.' + DRY),
 'breath_under_blanket': (8, False, 2, 'Ragged distressed panting breaths of a badly hurt person under a heavy blanket, wet, muffled, whimpering.' + DRY),
 'blanket_struggle': (4, False, 3, 'A person writhing and squirming under a heavy coarse wool blanket on a creaking hospital bed, fabric friction and bed springs.' + DRY),
 'dust_trickle': (3, False, 2, 'Plaster dust and fine grit trickling down from a ceiling onto a hard floor, a soft sandy patter.' + DRY),
 # overhead footsteps
 'step_above': (1, False, 6, 'A single footstep on old wooden floorboards in the room directly above, muffled through the ceiling, a dull thud and faint creak.' + DRY),
 'step_above_heavy': (1.2, False, 5, 'A single enormously heavy thudding footstep on the floor upstairs, a deep booming low thump through the ceiling, joists shudder.' + DRY),
 'ceiling_strain': (3, False, 2, 'Ceiling joists and old floorboards above creaking and groaning under great weight.' + DRY),
 # 4 The Walking Cane
 'cane_tap': (1, False, 2, 'A wooden walking cane tip tapping once on a linoleum floor.' + DRY),
 'scream_woman_run': (3, False, 2, 'A terrified woman screaming as she runs away, panicked and breathless.' + DRY),
 'scream_child_run': (3, False, 2, 'A terrified small child screaming and crying as it runs.' + DRY),
 'shout_man_run': (2.5, False, 2, 'A man yelling in panic as he runs, a wordless terrified shout.' + DRY),
 'run_step_adult': (.6, False, 8, 'A single fast running footstep, a hard shoe slapping a linoleum hospital floor.' + DRY),
 'run_step_child': (.5, False, 5, 'A single light fast running footstep of a small child in shoes on a hard floor.' + DRY),
 'door_pound': (1, False, 5, 'A fist pounding desperately on a heavy wooden door, one hard bang.' + DRY),
 'door_yank': (2, False, 3, 'A locked double door yanked and rattled violently by its handles, metal latch clanking.' + DRY),
 'mannequin_collapse': (2.5, False, 4, 'A wooden mannequin collapsing to a hard floor, limbs clattering, hollow wooden knocks, then still.' + DRY),
 # 5 The Mannequin Maze
 'mannequin_joint_creak': (1.5, False, 4, 'A tiny slow creak of a wooden joint turning, a mannequin neck rotating by itself.' + DRY),
 'mannequin_fingers': (1, False, 3, 'Small dry wooden finger joints clicking and flexing.' + DRY),
 'camera_raise': (1, False, 1, 'An old metal film camera lifted to the eye, leather strap and a small mechanical click.' + DRY),
 'camera_lower': (1, False, 1, 'An old metal film camera lowered from the eye, a strap rustle and soft clunk.' + DRY),
 'viewfinder_whir_loop': (6, True, 1, 'The faint quiet clockwork whir and tick of an old mechanical film camera held to the ear.' + DRY),
 'wood_crack_violent': (1.5, False, 2, 'A violent splintering crack of hard wood breaking apart, sharp and loud.' + DRY),
 'lunge_rush': (.8, False, 2, 'An extremely fast violent rush of something charging straight at the listener, short air whoosh.' + DRY),
 'dust_rush_past': (4, False, 2, 'A rushing cloud of fine dry sand and grit blowing past the listener on all sides, a granular hiss sweeping past and away.' + DRY),
 'dust_settle': (4, False, 1, 'Fine dry grains and dust pattering down and settling, sand trickling, fading to silence.' + DRY),
 'maze_air_loop': (15, True, 1, 'The empty hush of a large closed department store at night, faint air handling hum, very quiet.'),
 # 6 The Balancing Act
 'rope_strain': (3, False, 3, 'A taut thick hemp rope creaking under a person\'s weight, fibres straining and twisting.' + DRY),
 'floor_drop_open': (4, False, 2, 'Heavy wooden floor panels suddenly dropping open with a loud mechanical clunk, hinges bang, boards and debris falling away into a great distance.' + DRY),
 'wind_height_loop': (15, True, 1, 'Strong high altitude wind howling past, open sky, vast and empty, gusting.'),
 'fall_rush': (8, False, 1, 'The accelerating roar of air while free falling from a great height, rushing wind rising to a violent roar.'),
 'birds_far_below_loop': (12, True, 1, 'Distant birds far below over a vast forest canopy, faint and airy.'),
 # 7 The Drowning
 'tunnel_water_loop': (12, True, 1, 'Water lapping in a narrow flooded concrete tunnel, sloshing against walls, slow echoing drips.'),
 'water_inflow_loop': (10, True, 1, 'Water pouring and gushing in from a broken pipe into a flooded basement.'),
 'wade_step': (1, False, 5, 'A single slow step wading through knee deep water.' + DRY),
 'underwater_loop': (12, True, 1, 'Muffled underwater ambience, a deep low rumble and pressure, faint distant bubbles.'),
 'bubbles_exhale': (2, False, 3, 'A burst of air bubbles escaping from someone\'s mouth underwater, close.' + DRY),
 'pipe_groan': (4, False, 2, 'A metal pipe groaning under water pressure in a flooded tunnel.' + DRY),
 'submerge': (2, False, 1, 'Someone ducking under water, a splash and then everything muffled.' + DRY),
 'surface_gasp': (2, False, 2, 'A woman bursting up out of water and gasping desperately for air, coughing.' + DRY),
 'breath_panic': (8, False, 2, 'A frightened woman breathing fast and shallow in a tight confined space, close and trembling.' + DRY),
 # 8 The Sound Maze
 'whispers_close': (5, False, 3, 'Several voices whispering unintelligibly very close, overlapping hushed whispers.' + DRY),
 'child_crying': (6, False, 2, 'A small child crying softly somewhere in a dark building, sniffling sobs.' + DRY),
 'girl_giggle_far': (3, False, 2, 'A little girl giggling far away in an empty building.'),
 'bare_step': (.8, False, 5, 'A single slow barefoot step on a dusty concrete floor.' + DRY),
 'breath_behind': (2, False, 2, 'A single slow breath exhaled right behind the listener\'s ear.' + DRY),
 'dark_air_loop': (15, True, 1, 'A very quiet dark empty building, faint air and a distant low hum, almost silence.'),
 'music_box_loop': (12, True, 1, 'A small old music box slowly playing a simple lullaby, slightly out of tune, winding down.' + DRY),
 # 9 Sleep Paralysis
 'bedroom_night_loop': (15, True, 1, 'A silent old bedroom at night, a faint clock ticking in another room, very quiet.'),
 'bedroom_step': (1, False, 5, 'A single slow heavy bare footstep on old creaking bedroom floorboards.' + DRY),
 'mattress_sit': (3, False, 2, 'Someone slowly sitting down on the edge of an old bed, the mattress springs creak and the frame groans.' + DRY),
 'mattress_rise': (2, False, 1, 'Weight lifting off an old spring mattress, the springs relax.' + DRY),
 'breath_close': (6, False, 2, 'Slow heavy deep breathing of someone sitting very close in the dark, rasping.' + DRY),
 'whisper_ear': (4, False, 2, 'A raspy voice whispering unintelligible words directly into the listener\'s ear.' + DRY),
 'pressure_drone_loop': (12, True, 1, 'An oppressive low droning pressure in the ears, slow sub bass throb and faint tinnitus, no music.'),
 # 10 The Forest
 'forest_day_birds_loop': (20, True, 1, 'A peaceful sunny forest in the morning, many songbirds singing, a light breeze in the leaves, natural.'),
 'forest_day_wind_loop': (20, True, 1, 'A gentle daytime breeze in tall fir trees, needles and leaves rustling softly.'),
 'woodpecker_far': (3, False, 1, 'A woodpecker drumming far away in a forest.'),
 'branch_snap_behind': (1.5, False, 3, 'A thick dry branch snapping loudly under a heavy foot on a forest floor.' + DRY),
 'forest_dusk_still_loop': (20, True, 1, 'An unnaturally silent forest at dusk, no birds at all, only a faint low wind.'),
 'crow_far': (2, False, 1, 'A single crow cawing far away.'),
}
VOICE = {  # name: (voice, text). Performance tags in brackets are never shown.
 'vo_claire_hear_that': (CLAIRE, '[whispers, frightened] Did you hear that?'),
 'vo_claire_cant_move': (CLAIRE, '[strained, barely audible whisper] I can\'t... move.'),
 'vo_claire_go_away': (CLAIRE, '[terrified whisper] Please... please go away.'),
 'vo_claire_dont_look_down': (CLAIRE, '[nervous, quiet] Don\'t look down. Don\'t look down.'),
 'vo_claire_need_air': (CLAIRE, '[panicked, breathless] I need air... I need air.'),
 'vo_claire_been_here': (CLAIRE, '[uneasy, quietly] I\'ve been here before.'),
 'vo_claire_they_moved': (CLAIRE, '[whispering, unsettled] They moved.'),
 'vo_claire_nobody_here': (CLAIRE, '[shaken whisper] There\'s nobody under there. There\'s nobody under there.'),
 'vo_clown_beep_beep': (CLOWN, '[sing-song, creepy, playful whisper] Beep beep, Claire! [giggles]'),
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

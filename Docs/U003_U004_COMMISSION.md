# U003 + U004 — The Isolation / The Living and the Dead

**Commission:** combined first playable vertical slice of the cabin-haunting redesign.  
**Base branch:** `design/cabin-haunting` (descends from U002 and preserves prior releases).  
**Canonical design:** [GAME_DESIGN.md](GAME_DESIGN.md), revision 1.2 or later.  
**Status:** ready for owner commissioning. This document does not authorize implementation until the owner issues the launch prompt.

## 1. Goal

Rebuild Unwritten Memories around one intimate, isolated winter cabin and its surrounding woodland, populated by the sounds and routines of a family the player cannot see. This is a new beginning for the game, not another expansion of the memory Hall or a collection of unrelated horror experiments.

Make the first slice genuinely playable and emotionally credible, with an exceptional visual and audio atmosphere. Spend the overwhelming majority of creative effort on the cabin, forest, lighting, sound, family interactions and the feel of moving through this small property. Do not spend the commission on extensive test automation, rendering benchmarks, placeholder horror rooms or elaborate documentation. Deliver a cohesive experience the owner can walk through and react to.

## 2. Start and cleanup

- Read `CLAUDE.md`, `Docs/PROJECT_BRIEF.md`, `Docs/GAME_DESIGN.md`, this commission and relevant repository conventions. Honor the existing synchronization/preflight and GameDevTracker rules.
- Fetch the remote design branch; work from it on a new named milestone branch (suggestion: `milestone/u003-u004-cabin-haunting`). Check the local tree for owner work and avoid discarding unrelated edits. Do not merge the redesign into main or change/delete historical milestone branches or existing release tags.
- Inspect current scenes/builders, serialized references, packages, assets and asset dependencies before cleanup. Remove retired Hall, hospital, memory portals, numbered rooms, manuscript/typewriter story, mannequins, clown, burn ward, old humanoid shadows and detector systems from active gameplay, menus, scene list and build. Explicitly remove the scanning/beeping detector model, display, pings, activation/input bindings, instructions, dependencies and any fallback detector UI. No substitute handheld scan device. Remove unused legacy scene/code/assets from the new branch when confirmed safe; avoid merely hiding unused scenes indefinitely. Git retains prior versions. Retain all dependencies and useful production assets including the U000 woodland/cabin, material/prop collections, suitable audio, input, menus, graphics settings, Steam Audio and build/reporting infrastructure. Reuse relevant assets rather than rebuilding the good work from scratch.
- Respect current Unity/HDRP configuration, Git LFS, asset licensing and platform conventions. Avoid new paid assets. Never commit API keys, credentials or private configuration. No package churn without clear need.

## 3. U003 — The Isolation: environment

### Cabin and grounds

- One believable, compact, off-grid holiday property in a fictional place around Stabbursdalen, northern Norway. Near December 20, Christmas vacation, dark polar night. A lake or flowing water with dark open water amid snow and ice. No hospital silhouette or memory portals.
- Maximum combined cabin floor area approximately 175–200 m² (not per storey); target about 185 m². Review layout including a compact upstairs bedroom for Emily, parents' room, living/dining area, kitchen, bathroom, entrance, storage and clear stairs. Include garage and connected or adjacent toolshed. Secret basement access can be foreshadowed; do not reveal its history or final contents.
- Make the home feel occupied by Claire, Daniel and one child. A Norwegian local map, physical calendar crossed up to around December 20, Christmas decorations, ornaments and gifts, ordinary cookware and personal clutter. Use realistic geometry/materials, no giant empty corridors. Place objects thoughtfully; doors, stairs and walkways must remain usable. The car is missing; the garage reflects that absence rather than explaining it.
- Reuse the best earlier assets, but significantly improve lighting and environmental cohesion. Cabin should be recognizably the same property from the menu, exterior and interior. Preserve a clear route between the cabin, garage, shed, shoreline and nearby woods.

### Forest, darkness and light

- Rework forest density: walkable but with trees almost always close, irregular placement and varied trunks, branches, occlusion and undergrowth. Snow/ice across terrain and vegetation, believable scale. Make a few meaningful routes and landmarks rather than a huge empty map.
- Exterior illumination is extremely sparse, desaturated green aurora and subtle green-tinged fog; vary light gently and irregularly like a living flame. Never make the snow or fog broadly luminous. The atmosphere must remain dark first and beautiful second. The owner has specifically requested MUCH darker than previous prototypes, with the supplied Flick screenshot as a general contrast/near-black mood reference: predominant deep darkness, isolated pools of light, shapes that disappear into blackness. Do not copy any specific game's visual assets, level or imagery. Make this the default authored experience. Indoors, practical lights are individually authored with believable falloff and dark corners. Allow the player to navigate without turning the cabin into a brightly lit showroom. Avoid automatic exposure undoing the darkness; keep a sensible brightness setting.
- Make the far forest subtly disorienting: fog increases gradually with distance, and a player simply continuing outward (especially holding W) is gently biased into a looping path back toward the cabin. No visible barrier, hard teleport, forced camera snap or abrupt control change. Respect deliberate mouse input and release the effect close to the cabin. Tune until it feels like uncanny spatial impossibility rather than faulty movement; keep the immediate grounds reliably traversable.
- Use ambient audio that matches the actual surroundings: trees moving, wind, snow underfoot, ice/water, quiet wood creaks. Indoors, the muffled outside, heating and clocks, footsteps from upstairs. Resist constant loud background music.
- Update the main menu/loading/start view to the snowy cabin/woodland atmosphere. Begin much closer to the cabin, prominently framing its exterior among the nearby dark trees; use a restrained short move toward it for the New Game transition rather than a distant flight. Keep navigation, New Game, Continue, settings and Quit working. No obsolete story or title text referring to the author.

## 4. U004 — The Living and the Dead: invisible household

### Narrative foundation (developer spoilers, not revealed outright to player)

Claire and Daniel are BOTH already dead. Neither knows. Their only daughter is Emily. Daniel believes Claire is missing and initially assumes she drove to town to buy dinner because the car is gone. Claire hears him and tries to communicate. He cannot ordinarily perceive her voice or presence. Emily is experienced through faint, indistinct memory fragments rather than a fully voiced character. The truth of Emily's fate, the exact deaths, missing car, basement and ending must remain undecided. Do not write a final explanation or hint at one so explicitly that a later decision becomes impossible.

### Simulation

- Daniel is an invisible spatially located actor, not a constant voice-over. Implement a small but convincing daily schedule (meals, time in rooms, stairs, visits to Emily's room, garage/shed, sleep). Use purposeful moves with natural duration, position and footsteps, doors opening/closing at real hinges and reasonable interaction timings. He should continue when the player is elsewhere. No visible human models, reaching hands or Claire body. Use the same physical shell rather than duplicate render scenes.
- Emily is sparse spatial memory traces: a few muffled responses, light footsteps, occasional laughter or other appropriate sound cues, apparently responding to Daniel. Do not build a second fully autonomous, extensively voiced child AI or add another child. Daniel talks to her as if he hears every word. Claire may call out to Emily without a reliable direct response. Make the distinction between ordinary exchanges and intentionally ambiguous echoes legible through context.
- Use a hybrid of autonomous everyday routines and authored story sequences. Daniel may reassure Emily and occasionally ask her to go to her room. He sometimes retreats to the garage/shed and quietly reveals his worry where he thinks nobody is listening. Give him warmth first; later grief and sleep deprivation have contrast.
- Functional analogue clocks in multiple rooms agree with shared simulation time. Choose a workable vacation-time compression/pacing, configurable for later tuning. One kitchen appliance has a digital clock: proximity to Claire can disturb it in a restrained authored event. Daniel notices, remarks he must set it again, and visibly resets the digits without a body model. No relentless repeated glitching.
- Support distinct Claire/Daniel light perception without rendering two complete worlds. Physical objects and door states are coherent; a light may appear lit for Claire even if Daniel considers it off. Start with a simple, extensible implementation and one readable example. Include one optional small original light-switch anomaly if the core slice is stable: when the player toggles the switch and light is restored, a detail of Claire's perceived room has changed. For example, a chair has turned or an object is absent. Normally switches work normally; avoid repeated random swaps, forced flashing or a change that blocks navigation. Make this authored and extensible to later story events. Major shared damage and manifestation abilities belong to U005, not this slice.
- Preserve first-person movement and sensible E interactions. No reaching animations or unnecessary physical player model. Make interactables readable within the intended darkness. Dialogue, movement, interaction and simulation must always remain responsive while effects play.

### Sound and performance

Use the three approved ElevenLabs voice IDs supplied in the owner launch prompt. Confirm access using a small request before producing a batch. Preserve each identity consistently. Use the current available authorized quota only, no purchases or upgrade; start with essential lines and report actual usage. If API access, quota or a provider policy limits a recording, use temporary appropriate licensed audio/subtitles instead of blocking the environment build or circumventing restrictions. Do not commit credentials. Keep dialogue clips addressable independently of provider voice IDs so voices can be replaced without editing story logic.

- Claire: normal adult delivery, confusion, hesitation, attempts to reach loved ones, frustration. Understated performance; no incessant monologue. Daniel: initially affectionate, reassuring, quietly worried later, with subtle conversational pauses and a convincingly vulnerable private moment. Write natural one-liners and short exchanges with performance directions suitable for the voice model, rather than long narrator segments.
- Emily: the bulk of her presence should be indistinct memory material, not long crystal-clear speech. For appropriate source recordings use tasteful in-world processing such as occlusion, soft filtering, distance, reduced level and mild memory-like reverberation, not heavily distorted effects. Never force intelligibility or invent a second voice. Keep source and processed audio separate so they can be replaced later; use only sources/transformations permitted by the provider or license. When meaning matters, use an authored subtitle of what Daniel appears to understand; otherwise use captions such as [Indistinct reply] or [Distant conversation]. His responses should make exchanges believable.
- Spatialize family footsteps, voices and effects using credible physical locations and Steam Audio; wall/door occlusion and distance should be obvious but not exaggerated. Subtitle all intelligible speech, including Claire. Don't reveal inaccessible conversation via subtitles. Author essential clues so they can be recovered if missed; optional ambient conversations may be missed. Never repeat important dialogue endlessly or fire it several rooms away unheard. Avoid stacking multiple speaking lines or out-of-place emitters.
- Prioritize sound design and actual player hearing over raw quantity. Mix silence, ambience, specific room sounds, conversation and emotional beats. Maintain usable levels with dialogue intelligible when intended and otherworldly sounds distinct.

## 5. Playable opening sequence

Use creative freedom over natural staging and dialogue, not over the core truth. Target a short coherent exploratory slice, roughly 10–20 minutes as a proposed first playtest length; don't enforce a timer or pad it. Example progression:
1. New Game transitions from the dark lakeside cabin exterior into the actual cabin. Claire comes to herself and explores without an obvious explanation or giant exposition screen.
2. Hear Daniel talking to Emily in the kitchen/living room: ordinary breakfast or holiday chatter, reassures her Mum likely went to town. A faint or mumbled reply, interpreted naturally by Daniel.
3. Claire attempts to answer or call out. Daniel continues without reaction; Claire can acknowledge the unsettling lack of response without spoiling the truth. Give the player independent movement and clear spatial cues rather than a cutscene of disembodied voices.
4. See the house operating: Daniel moves through rooms, doors, stairs and routine; clocks run. A small contradiction such as a plate left untouched or a response Claire cannot decipher hints something is off.
5. The appliance clock glitches near Claire and Daniel resets it, providing a concrete shared-reality event. Let the player witness or hear the appropriate follow-up.
6. Free exploration of cabin, grounds, garage/shed and woods with the forest return effect. A credible optional private moment of Daniel's concern (“Love… where are you?”), ideally located where he naturally retreats.
7. A single restrained supernatural tease if the core is polished: an impossible mirror that looks into the dark trees, a fleeting surface shadow, an unsettling sound upstairs, or a switch-triggered room-detail change as described above. No old humanoid shadow models, detector, generic chase or horror room. Do not implement the full U006 encounter set; do not force a jumpscare or reveal the basement answers.
8. End the slice at a natural unresolved beat (and allow continued exploration or a clear milestone ending). No final reveal, tragedy cutscene or choice of Emily's fate.

Build a save/continue path that resumes a coherent stage and avoids duplicating one-shot dialogue. Allow controlled dev skip/reset if useful for playtesting, not visible cheating or mystery spoilers in normal play.

## 6. Scope and polish

Not part of this commission: full manifesto/manifestation powers, seven overloads, secret basement story, completed shadow repertoire, mirror jumpscare sequence, sleep-paralysis encounter, finale, additional characters, conventional combat, inventory/puzzles from previous builds, or speculative narrative explanation. Leave clear extension points. The existing GDD contains later ideas; do not implement them all now.

Keep graphics settings, including a conservative Performance option suitable for a laptop, and developer overlay where helpful. Improve the dark visual style in all usable settings, avoid excessive mirror rendering or thousands of bespoke dynamic lights/particles. Render cost matters, but don't spend this creative iteration benchmarking every mode. Verify the scene on the available hardware and report major performance issues honestly.

## 7. Delivery

- Prioritize actual playable substance and audio/visual feel. Keep verification proportionate: successful compile, Windows x64 build, and a short human-style playthrough or focused smoke check for first scene, doors/stairs, family routing, subtitles/audio, clock, forest return and save/continue. Fix blockers. Do not undertake a massive new automated suite or prolonged software-rendered screenshot benchmark unless necessary for a blocker.
- Use the existing FrogBox tracker, build/check scripts and honest reporting. Update milestone/current docs to reflect what was actually delivered; update canonical GDD only for approved creative changes. Keep implementation choices and remaining questions separate.
- Commit and push your milestone branch, leaving old tags/releases untouched. Produce a versioned Windows x64 build and GitHub pre-release asset following repo conventions; update the version string and latest build pointer. If the build is blocked, clearly report why and do not claim a successful release. Do not merge main.
- Report the branch/commit, build/release link, actual voice generation and credit use, important visual/audio improvements, cleanup/reuse summary and limitations. Keep the final report clear and practical for Chris's playtest.

**Success is not how many features have been implemented. Success is standing inside a dark winter cabin, hearing a father speak to an apparently present child, trying to contact him, and feeling that something is profoundly wrong — without the game ever needing to tell the player why.**

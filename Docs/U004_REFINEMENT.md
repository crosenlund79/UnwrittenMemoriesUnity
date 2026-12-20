# U004 Refinement — The Cabin Must Feel Real

**Base:** delivered U003/U004 cabin-haunting build, pre-release u004 (0.3.0-U004).  
**Branch:** milestone/u004-refinement, based on milestone/u003-u004-cabin-haunting.  
**Canonical design:** Docs/GAME_DESIGN.md revision 1.3.  
**Scope:** all 35 owner playtest observations, a coherent environment quality pass, revised forest mechanic, developer cheat menu and original musical theme. This is not U005 or a new story chapter. Owner launch prompt authorizes work.

## Main objective

Preserve the newly built cabin, family simulation, story, darkness, snowy woodland and sound. Improve fidelity and physical credibility across the entire property, not merely the specific screenshots. In this game supernatural events are intentional and should stand apart from ordinary reality. Accidental levitation, clipping, floating lights, untextured models and broken walls destroy that distinction. Prioritize visible, audible results and actual playability over lengthy test suites and benchmarks.

Read CLAUDE.md, project brief, GDD and current milestone notes. Check local and remote synchronization, retain any unrelated owner work, respect existing Unity/HDRP, Steam Audio, Git LFS and FrogBox conventions. Fix generated scenes in their actual builders, prefab sources or placement rules so corrections survive regeneration. Reuse relevant high-quality assets, use appropriately licensed free alternatives or create suitable geometry/materials; no paid asset purchases. The prior U004 release and milestone branch remain intact.

## A. Asset and environment corrections (Observations 01–32)

These are all specific playtest defects. The original cause of several is not verified; inspect before replacing. The list is not permission to redesign the cabin or lighten its atmosphere.

| ID | Owner observation | Required result |
|---|---|---|
| 01 | Kitchen stove is too small for the opening | Fit the full appropriate gap between cabinets, align top with adjacent countertops; preserve believable proportions and relocate pot/colliders. Resize the cabinet gap if needed rather than stretching stove unrealistically. |
| 02 | Grandfather clock looks disassembled; dial floats forward | Correct face and hands inside casing, remove duplicate or floating geometry, align to original model; keep analogue time synchronization. |
| 03 | Indoor Christmas tree sways in wind | Remove wind deformation from this indoor tree; ornaments and lights remain attached and stationary under normal circumstances. Preserve intentional supernatural movement for later. |
| 04 | Wood-burning stove looks like an oil drum | Use a believable Scandinavian cast-iron wood stove: proper access door, glass or appropriate firebox, visible embers/firewood, handle, flue, hearth, restrained flickering light and crackling. Keep surroundings dark. |
| 05 | Unfinished white bear overlapping chessboard | Fix or replace teddy prefab with convincing plush, cloth, stitching, features; place naturally beside board. |
| 06 | Books embedded in bookcase shelves | Place all books on correct shelf surfaces, no intersection or levitation; retain arrangement variety. |
| 07 | Giant pill-like slippers/loafers in entrance | Replace primitive blocks with recognizable, correctly sized footwear with soles and openings; place on floor. |
| 08 | Claire needs extremely subtle personal illumination | See B below. |
| 09 | Master bed bedding clips through footboard | Correct size and placement of mattress, duvet and blankets; use believable draping without intersecting the frame. |
| 10 | Bathroom toilet points toward wall | Reorient assembly; mount cistern/pipe on wall, bowl faces into room. Correct colliders. |
| 11 | Bathroom sink backwards | Orient raised rear rim and taps toward wall; position beneath mirror; check fixtures. Mirror too bright as well. |
| 12 | Mirror shows a fixed forest image | See C below; replace with actual live perspective-correct exterior view. |
| 13 | Inward-opening door slices through box | Move obstruction; inspect full door swing across property. Doors must never pass through static props or walls; stop against relevant movable obstructions naturally. Preserve Daniel's door interactions and navigation. |
| 14 | White bear embedded in wrapped present | Correct bear globally and arrange beside/on gifts with proper support, no overlap. |
| 15 | Plate floats above kitchen sink | Rest it at bottom or against side. Check cookware and crockery. Preserve intentional family plate movement. |
| 16 | Apparent duplicate sink beneath microwave | Inspect prefab; eliminate inappropriate sink opening beneath microwave, provide solid counter, retain functional microwave digital clock and its events. |
| 17 | Staircase upper/lower wall gap exposes kitchen | Close junction between levels; correct geometry, material alignment, visibility and collision. |
| 18 | Untextured white doll | Give recognizable clothing, features, hair and materials or replace it with a suitable toy. |
| 19 | Emily's desk lamp points wrong way; missing lower window geometry | Align lampshade/light toward drawing surface; repair lower frame/sill and gaps. Preserve drawings and Christmas star. |
| 20 | Another identical unfinished white teddy bear on couch | Correct all instances of prefab; ensure support and plausible positioning; use visual variety instead of repeated identical props. |
| 21 | White untextured suitcase | Correct material and detail: believable luggage, handle, seams and fasteners. |
| 22 | Hospital bed and white typewriter in cabin | Remove obsolete institutional bed and writer prop. Replace bed with normal wooden domestic bed, mattress, bedding and pillows. Remove typewriter; no writer-story remnants. |
| 23 | White crib | Remove it completely; Emily is the only child (approximately nine), not a baby. Use age-appropriate furnishings if needed. |
| 24 | Rocks and fallen branches/logs bounce or float outside | Remove any wind deformation/incorrect animation from rigid props; ground them properly. Preserve wind on living outdoor vegetation. |
| 25 | Suspended forest triangles disappear when approaching | Diagnose affected meshes/LOD/billboards/shaders/transparency/wind. Correct artifact at all view distances, preserving efficient LODs. Cause not confirmed. |
| 26 | Toolshed exterior corner is see-through | Close wall junction, fix structural geometry/material/occlusion/collision and light leakage; inspect all outbuilding seams. |
| 27 | Axe floats beside chopping area | Set axe into or on chopping block, lean on woodpile or rest on surface; no accidental movement. |
| 28 | Firewood stack has excessive holes and flat plate-like snow on top | Restack with believable supported logs, varied split/bark surfaces and tight contacts, only realistic small gaps. Snow should conform to irregular pile contours rather than a flat slab. |
| 29 | Toolshed workbench bulb floats outside red lamp | Mount bulb within shade; point actual emitter through correct opening toward bench; fix visible source, shadows and fixture alignment. |
| 30 | Skis resemble painted planks | Make recognizable cross-country skis with curved tips, bindings, poles/straps/baskets and plausible adult/child sizes; arrange naturally in rack or against wall. |
| 31 | Floating toolbox on shelving | Rest firmly on shelf; inspect all tools, cartons and stored objects. |
| 32 | Long caged fixture has a warm point bulb in its middle | Prefer keeping cage and illuminating full-length fluorescent tube, using cold slightly blue-white light and restrained bloom. Alternatively use a physically matching conventional fixture. Do not broaden overall ambient illumination. |

### Property-wide quality pass

Walk through every room, both floors, garage, toolshed, porch and adjacent grounds. Systematically correct object support, scale, rotation, missing/default materials, incorrect duplicate prefabs, mesh intersections, fixture lights, door opening envelopes, and wall/floor/ceiling/window seams. Use temporary editor/inspection lighting if necessary, never ship it as a new default. Check material assignments and generated placement logic rather than repeatedly patching one instance. All lights should originate from their actual fixtures. Wind only moves objects that plausibly respond to it. Do not remove intentional object animations or story-relevant interactions. Maintain the existing domestic Christmas warmth as tiny isolated pools of light, contrasted with genuinely dark surroundings.

## B. Personal light (08)

Claire should emit her own very faint, soft personal light with a VERY short range, primarily to make close switches, handles and interactables findable. Initial tuning suggestion approximately 0.8–1.2 m, rapid falloff, diffuse non-directional and low intensity. No flashlight model, beam, visible aura, or detector. It must not reveal rooms, brighten distant snow, remove deep darkness or change Daniel's perceived light state. Keep intensity adjustable for tuning and cheap on laptop GPUs.

## C. Live impossible mirrors (12)

Replace fixed images with real live views of the snowy exterior. The view must feel like looking through an impossible window: correct relative perspective/parallax when Claire moves and looks, dynamic trees, fog and aurora, no ordinary reflection and no Claire body. Match actual perpetual-night exposure; no daylight image or television-like bright emission. Prefer a perspective-correct portal/window camera and render texture or equivalent method appropriate to HDRP. Preserve future capacity for outside viewpoints of the cabin and shadow encounters. Only render visible relevant mirrors, use appropriate texture size/quality settings; avoid reintroducing previous mirror performance spikes. Check near/side angles and visibility transitions. Do not commission full mirror jumpscares here.

## D. Forest replacement (33) — crucial

Delete all old automatic yaw/steering/turning logic. Never rotate, translate, teleport or otherwise take control of Claire or her camera to force a return. Preserve player movement, mouse input and exploration.

1. Within the normal property radius, unrestricted movement and familiar terrain/layout. As distance from the property increases, smoothly grow fog until distant landmarks and the original cabin are completely hidden.
2. At sufficient distance, relocate the existing cabin/property ahead of Claire, behind dense fog. A distant light source is the first visible clue, gradually resolving into the same recognizable cabin as she approaches. The player remains exactly where she is and keeps her heading. Use the existing cabin, not unmanaged duplicates or scene resets. Conceal all relocation; preserve state, time, household positions/routines, doors, props, narrative and save data. Relocate a coherent property root or logically equivalent layout including nearby garage/shed, lights/nav/occlusion/audio and usable access where necessary. Keep relocation safe with terrain/trees, no floating building or physics/nav disruption. Do not let the player see the original and new cabin simultaneously or hear duplicated household.
3. If she chooses to turn and continue away instead of approaching, repeat the fog/return event in the new direction. Count distinct deliberate refusals after a cabin has been revealed, not frames, temporary camera turns, standing still, or ordinary exploration.
4. On the third such refusal Claire comments on how strange it is that she keeps encountering their cabin. Record in her approved existing ElevenLabs voice (example, natural understated delivery: "No... that's our cabin. How is that even possible? I’ve been walking away from it."). This line is not a spoiler and should play once per cycle.
5. On the fourth refusal escalate tension subtly. On the fifth refusal, original dark surface-like shadows emerge from the ground, seize Claire and drag her beneath the snow, ending the run. No old humanoid shadow models, detector or visible player body; use ground-bound effects, spatial groans, controlled downward viewpoint and blackout as appropriate to the authored ending of the encounter. Do not subject the player to camera takeover before the final death sequence. Do not explain how a dead protagonist can die; provide a clear game-over/retry or checkpoint path without corrupting story progress.
6. Approaching/returning to the cabin ends the active cycle; reset the refusal count on genuine return, tune thresholds and protect against accidental triggers. Do not force the player to spend excessive time in fog to reproduce the encounter. Preserve current save/continue behavior and store necessary loop state coherently.

Implement as a configurable state machine with inspector/debug tuning and expose progression to cheats below. Verify in play: the player holds W, turns freely, sees the light become the cabin, deliberately refuses multiple times, hears the third warning, sees the fifth-ending sequence. If true relocation has architectural constraints, solve them without violating the no-player-movement rule; report the actual solution.

## E. Cheat menu (34)

Add an option in Settings, disabled by default, to enable a clearly labeled developer/cheat menu (suggested F8). It should be accessible from gameplay, support keyboard/mouse, close cleanly, and leave ordinary HUD unchanged when disabled.

- Visualize current date, in-game time and story stage in the menu (optionally small overlay when enabled).
- Advance time in convenient increments and set a chosen time; pause/resume simulation time; clocks must agree with the simulated time. Respect the story schedule and avoid firing a cascade of stale dialogue.
- Advance story to the next existing beat or select existing stages, updating prerequisites/state coherently. No future content pretending to exist.
- Trigger specific implemented events by meaningful name (e.g. microwave clock, light switch anomaly, Daniel private conversation, family dialogue, forest returns/third refusal/fifth encounter). Derive list from actually implemented events where practical, no inert buttons.
- Useful diagnostics: Daniel's current activity/location, current forest refusal count; reset forest cycle. Any diagnostics or trigger controls for manifestation are only for systems already present; do not implement U005's full powers now.
- Cheats must remain opt-in, not redefine normal gameplay. Do not leak plot spoilers in normal UI. Use this menu to rapidly reproduce and visually verify events.

## F. Original musical theme (35)

Create a memorable original musical identity for Unwritten Memories, not a generic horror drone or existing melody. Suggested creative direction: sparse melancholic piano motif, distant cello, soft ambient textures, emotional longing and loss with uneasy harmonic color. Develop a recognizable theme for the main menu, possibly a shorter sparse or dissonant variant for a meaningful in-game beat. Keep substantial silence and allow family voices/woodland audio to dominate. Music should not mask spatial sounds or telegraph every scare.

Use a suitably licensed original composition/generation route (ElevenLabs if available and authorized, otherwise original composition using suitable instruments). No extra purchase or subscription. Use authorized remaining audio credits only, reuse existing clips wherever useful and report generation and credits; if a provider or quota blocks new audio, report and deliver the remaining work, with replaceable audio slots. The three established voice IDs are already in the project/audio manifest or owner prompt; keep Claire, Daniel and Emily consistent. No dialogue rewrite of the main story.

## G. Deliver

No U005 manifestation suite, full new chapter, hospital elements, extra family members, or answers to unresolved story questions. Preserve the existing narrative and the cabin's dark atmosphere. Implement all numbered observations as appropriate, fix root causes, and ensure the actual generated scene and Windows build contain the corrections.

Focus verification on real rendering and a short practical walkthrough: all named props, door swings, wall gaps, static tree/rocks, forest distance artifacts, live mirror perspective and darkness, personal light, full five-refusal forest sequence, cheat-time/story/event controls, existing household/clock/dialogue continuity, theme volume. Compile and export Windows x64 through the existing FrogBox tracker/build conventions. Avoid broad new automated test suites or lengthy benchmarks. Document any remaining limitations honestly.

Update milestone and changelog, version the refinement appropriately (suggested U004-R1 / 0.3.1-U004-R1), commit/push this refinement branch and publish a new Windows pre-release per conventions, not overwrite the old u004 build/tag. Leave main and historical branches alone. Supply the actual release/build link and a concise change summary covering each grouped issue, any remaining defects, and actual audio credit use. No claims of unperformed testing.


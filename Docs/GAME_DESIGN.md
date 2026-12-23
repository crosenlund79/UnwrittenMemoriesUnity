# Unwritten Memories — Game Design Document

**Revision:** 1.4 — 21 December 2026  
**Project:** UnwrittenMemoriesUnity (Unity, Windows x64)  
**Status:** New creative direction; implementation milestones require owner approval.  
**Audience:** Chris / FrogBox Games, Claude and other development collaborators. **FULL STORY SPOILERS.**

## 1. Authority and purpose

This is the canonical design for the cabin-haunting redesign. It supersedes the creative direction of U001/U002, including the Hall of Memories, the fictional-author narrative and the old Shadows of Death implementation. Historical documentation and releases remain useful as records and asset references, not as instructions to continue those storylines.

Requirements marked **Established** reflect the owner’s decisions. **Proposed** describes sensible implementation or narrative suggestions that can be refined during playtesting; do not mistake them for approved canon. **Open** means the owner has not settled the question. Read this document before planning or implementing any new milestone. If a new owner instruction changes the design, update this document alongside the relevant milestone notes. Do not silently restore superseded ideas.

Prioritize making the experience look, sound and feel like a cohesive horror game. A polished, believable small environment matters more than a large collection of unrelated mechanics or proof-of-concept rooms.

## 2. Premise and experience (Established)

Claire is on a family vacation in an isolated winter cabin in northern Norway with her husband Daniel and their only daughter Emily. Both adults are already dead when the game begins, but neither understands this. Daniel believes Claire is missing: the car is gone, and initially he assumes she drove to town to buy dinner. The exact circumstances of both deaths, the missing car and Emily's actual fate remain open.

The player inhabits Claire in first person. She experiences the cabin and its surroundings as if she is alive, but cannot see the other family members or herself. Daniel appears to inhabit the same property and follows a plausible household routine. He cannot ordinarily see or hear Claire, and neither parent receives reliable direct replies from Emily. Instead, the child's presence is conveyed through faded memories, indistinct replies, footsteps and laughter; Daniel answers these fragments as though he can understand them perfectly. Claire gradually learns to affect the shared property, but increased emotional intensity can lead to dangerous, involuntary manifestations.

The secret basement remains a central mystery. Daniel's growing fear, the elusive presence of Emily, and Claire's own frustrated attempts to make contact are the emotional core. The earlier finale in which Claire actually kills her living family no longer applies. A perceived departure, catastrophic manifestation and tragic aftermath remain possible narrative beats; whether they are a distorted recollection of the original tragedy or something else is open. Do not decide Emily's fate or the precise ending without owner approval.

The player should progressively understand the supernatural rules and the mystery through consistent environmental evidence, dialogue and reactions. Ambiguity about the truth is desirable; ambiguity about whether the controls or game are broken is not.

### Design pillars
- **Intimate psychological horror:** one recognisable home, ordinary family life increasingly disrupted.
- **Overlapping realities, one household:** two dead adults unaware of their condition, an elusive child's presence, shared consequences and distinct perceptions.
- **Helplessness becomes danger:** Claire initially cannot reach the people she loves; growing power threatens their perceived household.
- **Darkness and sound:** restrained light, directional audio, silence and subtle moving silhouettes carry the horror.
- **A coherent story:** interactions reveal new information or affect emotional stakes. No disconnected attraction-style horror rooms.

### Core gameplay loop (Proposed)
Explore the cabin/grounds → listen to and follow family activity → inspect physical clues or try to communicate → discover new information and gain manifestation ability → observe how the household responds → advance the unfolding mystery. Allow quiet exploration between authored beats. The finale is story-driven; there is no approved combat, conventional monster-hunting, score, or stress-death fail-state system.

## 3. World and geography (Established)

A fictional isolated property in the Stabbursdalen area of northern Norway, in the dark winter around December 20. The family is on Christmas vacation, away from normal services. The absent car and winter conditions make leaving difficult. Treat perpetual night as the visual/story direction rather than a commitment to reproduce exact real-world geography or hydrology.

### The property
- A cabin with a **combined floor area no greater than approximately 175–200 m²**; keep it comfortably within 200 m², not 200 m² per floor.
- A garage and adjoining or nearby tool shed. A secret basement associated with the cabin, initially unknown to Claire and family.
- Snow and ice around the cabin. A nearby dark, partly open lake or flowing water in the local water system.
- Walkable grounds and a surrounding forest, not a sprawling open world. No unrelated locations or memory portals.
- An in-world Norwegian-language local map establishes the location. A physical calendar has preceding days crossed out to around December 20. Ordinary Christmas decorations, belongings and holiday preparations make the cabin feel occupied.

**Proposed layout:** two compact above-ground floors, with a living/dining area, kitchen, bathroom, entry and stairs; Emily's room upstairs, parents' room and necessary storage. Allocate approximately 185 m² across the floors and account for the basement in the overall footprint planning. Keep routes readable, especially stairs, doors and access to the garage/shed. Final layout and the basement's size are subject to review.

**Established (U004 R2):** the whole upper floor is the parents' bedroom, a little more luxurious than the other rooms, with a dormer window nook over the porch side. Claire wakes there and Daniel sleeps there. The downstairs bedroom is a guest room. Emily's room stays upstairs. Interior doors are Scandinavian painted panel doors (cream, sage, Nordic red, one blue for Emily); the toolshed, garage and the cupboard under the stairs keep rustic plank doors. The rooms show ordinary Norwegian family life (woven runners and cushions, set table, winter clothing, belongings) with quiet signs of neglect: an overturned chair, cobwebs, dust, crooked frames and flies.

### Forest
The forest should be considerably denser than U000 while remaining traversable. Trees should almost always be close, with irregular spacing, undergrowth and occluding trunks rather than tree-grid corridors. Nearby routes allow exploration of the shoreline, woods and outbuildings. The forest is both a place to investigate and a source of dread; the cabin remains a recognizable anchor.

Farther from the cabin, fog gradually thickens until it conceals the property and surrounding landmarks. Never steer, rotate, teleport or otherwise take control of Claire or her camera. Instead, when Claire has gone far enough, conceal the original cabin and relocate the same property ahead of her within the fog. The first identifiable thing in the distance is a light, gradually revealing the familiar cabin. Preserve the same household, clocks, doors, objects, progress and logical property; no duplicate cabin. If she turns away and deliberately continues into the fog, repeat the phenomenon. On the third deliberate refusal to approach the returned cabin, Claire remarks that it is strange she keeps coming back to it. On the fifth refusal, original surface-like shadows emerge from the ground, seize Claire and drag her beneath the snow, ending the run (game over; checkpoint/retry behavior to be tuned). Do not spoil the fact that she is already dead. Returning to the cabin ends the active cycle; reset rules and thresholds should be tuned for a fair, readable experience. No old shadow detector or humanoid models. Outdoors the night is foggy even near the house (Established, U004 R2); the escape fog is much thicker and distinct from it. The move is prepared while the fog closes, a little each frame, so that nothing stutters when it happens.

## 4. Visual direction (Established)

**First and foremost, a horror game.** The owner explicitly wants the game MUCH darker than previous builds: deep near-black areas, isolated faint pools of light, and uncertainty about what lies just beyond those pools. The supplied Flick reference is a darkness/mood target, not a request to reproduce its specific visuals or levels. Do not brighten the forest or interiors to look like daytime or a conventional attractive environment demo. Preserve shadow detail just enough to navigate and recognize essential interactive objects; optional brightness accessibility adjustments must not brighten the default look.

- Sparse aurora is the exterior light source, with a deep, desaturated green cast and similarly subtle green-tinted atmospheric haze or fog. Aurora illumination varies very gently over time, like a living flame; avoid rapid flicker or strong colored floodlights.
- Snow should reflect the available light naturally, without lifting the entire scene into bright gray. Sky, trees, water and fog retain depth and darkness.
- Warm indoor practical lights may contrast with the cold exterior, but keep Claire's perception dark and unsettling. No indiscriminate ambient fill, exaggerated emissive surfaces or aggressive exposure that negates darkness.
- A believable lived-in Norwegian winter cabin: wood, frost, condensation, everyday clutter, Christmas objects, nuanced material textures and natural object proportions.
- Claire has no visible first-person body, reaching hands, or ordinary mirrored reflection. No visible humanoid meshes for the family. Their movements are represented by sound, interaction and physical traces. *(Lifted by the owner for the character feasibility prototype only, December 2026: `CLAIRE_PROTOTYPE.md`. Whether Claire gets a body in the game is open.)*
- The opening/loading/menu view starts much closer to the cabin, with the cabin itself recognizable in the dark snowy woods and a restrained short move toward it on New Game rather than a distant establishing flight. No hospital silhouette.
- Completely remove the scanning/beeping device (old purple detector), including its model, UI, pings, input bindings, tutorials and gameplay dependencies. Do not use the U001 shadow creatures or their animated humanoid geometry. Reference the atmospheric idea of agonized wall shadows from the film Ghost, not its specific visuals or assets; create original silhouettes and audio.

Claire emits an extremely faint, soft, very short-range personal illumination (an initial tuning range around 0.8–1.2 m is proposed) to help locate nearby switches, handles and props without a flashlight or visible beam. This belongs only to her perceived reality. Preserve near-black distance and existing darkness.

**Proposed:** use restrained depth-of-field/distant haze to obscure distant forms if it improves perception without making navigation or accessibility worse. Darkness must be reviewed in a playable build; expose sensible brightness and graphics settings without erasing the intended aesthetic.

## 5. Characters and dialogue

### Established
| Character | Role | Arc |
| --- | --- | --- |
| Claire | Adult female protagonist, mother, wife; dead but unaware | Confusion, attempts to reconnect, fear/frustration, growing power, loss of control |
| Daniel | Father and husband; dead but unaware; protective of Emily | Initial reassurance, worry, private grief, sleep deprivation, unsteady composure |
| Emily | Only daughter; presence experienced through faded memories; actual fate unresolved | Apparently ordinary holiday activity, fragments of responses, increasing ambiguity |

**Established cast:** Claire, Daniel and Emily; no second child. **Proposed ages:** Daniel 39, Emily 9. Confirm ages before locking the casting and recording scripts. Use Mum/Dad naturally; no surname is required.

Claire retains ElevenLabs voice ID `zwXJekcXXhKWo2NhxDc5`. Daniel receives a distinct, believable adult voice. Emily's intelligible dialogue must be kept to an absolute minimum; use sparse, deliberately indistinct memory fragments and subtitles where an authored exchange requires meaning. Daniel reacts to these as if he heard her clearly. Use appropriately sourced audio and restrained muffling, distance, occlusion and memory-like treatment; avoid conspicuous synthetic distortion. Keep audio sources replaceable and obtain approval for voice choices and any new paid generation budget before bulk production. Reuse existing compatible assets where helpful. Record natural short exchanges, interruptions, breaths, crying and varied emotional states rather than long synthetic-sounding speeches. Keep the same voice identity across emotional takes. All performances must sound like a family, not exposition read aloud.

Daniel's worry is initially hidden from Emily. Occasionally he asks her to go to her room and retreats to the garage or shed, where the player may hear him sob or whimper, e.g. “Love… where are you?” Over subsequent nights his voice becomes audibly more exhausted and unstable; Emily's apparent reactions are sparse, ambiguous memory fragments. Use affectionate/ordinary conversations early so later distress has weight.

Claire speaks and responds to what she hears. If Daniel calls her name, she may answer, but he continues as though he heard nothing. When Claire calls out to Daniel or Emily, she receives no reliable direct reply. Both parents may address Emily; Daniel behaves as though he understands her muffled replies. Make these situations feel intentionally unsettling rather than like missing NPC scripts. Exceptions are authored supernatural events, not ordinary conversation.

## 6. The living household (Established)

Simulate Daniel as a spatially located invisible actor with a plausible daily routine: moving between rooms, meals, rest, opening and closing doors, and visits to outbuildings. His activity continues when Claire is not watching, and he becomes less able to sleep as the story progresses. Emily is represented by carefully staged spatial traces and memory events that may appear to form a routine; do not require a fully independent visible or speaking child NPC. Neither parent knows the truth. A proposed clue is a breakfast Daniel serves and later clears despite it remaining untouched.

Mix everyday autonomous behavior with authored narrative sequences. Script important scenes and synchronize the participants while leaving the player able to move. Family members respond in a believable way to physical incidents, furniture and door state; they are not merely disembodied voice triggers.

### Time
- Several visible functional **analogue clocks** throughout the home; their time agrees with the family schedule.
- One kitchen-appliance digital clock is the exception. Its digits react when Claire approaches. The family may notice, the husband may remark that he is setting it again, and Claire can see the clock change even though she cannot see him.
- The holiday schedule should feel ordinary: waking, meals, play, time alone and sleep. As days/nights progress, the father sleeps less and concern escalates. Actual gameplay time may be compressed or advanced through story gates; the time scale and number of days are open.

### Spatial audio and accessibility
Steam Audio and spatial emitters should make the location, distance, occlusion and movement of each family member credible. Hear footsteps from above, from the room next door or from stairs; differentiate Claire, Daniel and Emily's apparent footsteps or other traces. Doors and walls muffle sound. Escalating footsteps upstairs can be particularly unsettling.

Most substantial dialogue is delivered while Claire is within plausible listening distance, but optional talk can happen elsewhere. Never broadcast every line globally or make the family follow Claire unnaturally just to deliver dialogue. If speech is not intended to be understood, play muffled indistinct conversation rather than fully intelligible words; subtitles show e.g. [Distant conversation], not the private content. Subtitle every intelligible line, including Claire's, and caption important nonverbal sounds where appropriate. Emily's muffled memory replies are a specific authored exception: subtitles may convey the words Daniel believes he heard when that is narratively intended. Otherwise use a neutral caption such as [Indistinct reply] and preserve the uncertainty. Ensure central plot revelations remain discoverable if the player misses an optional conversation (revisit, alternative clue, or another believable conversation).

### Musical identity (Established goal; composition proposed)
Create an original recognizable musical theme for the game. A sparse, melancholic piano motif, distant cello and restrained ambience are proposed to communicate family loss and longing as well as dread. Use sparingly: a menu cue and occasional variations or fragments in gameplay should leave room for silence and spatial family audio. Do not copy existing compositions.

## 7. Two realities and shared objects (Established)

Daniel and Claire perceive the same physical space differently; Emily's apparent presence is another layer of memory, not proof she is physically there. A lamp Claire sees switched on need not be switched on for the family; conversely, they may use a light that gives Claire little benefit. Avoid a second fully rendered world or duplicated scenes merely to implement this distinction.

**Proposed model:** a shared physical state for objects, fixtures and doors, plus separate perception/lighting and event state. Maintain coherent consequences (e.g. a shattered bulb is broken in both worlds) and persist changes. Invisible family actors can manipulate objects. Animate only what Claire reasonably perceives: a door handle turning, door swinging, thermostat changing, a carried lightbulb floating/bobbing through the air. When the father replaces a bulb, obscure the fiddly insertion behind the shade; play the screwing sound rather than rendering invisible hands. Everyday interactions should be subtle and readable, not constant exaggerated floating props.

### Light-switch anomalies (Established direction; exact events proposed)

A normal light switch normally operates its light. On rare, deliberately chosen story beats, toggling a switch also changes the perceived room during the moment of darkness. This should be a distinctive use of Claire's unreliable reality, not a copy of a specific game's scenes or mechanics beyond the general switch-triggered environmental change. For example, a chair may face the other way, a place setting may be absent, or an ornament may appear broken when light returns. Keep changes authored, meaningful, subtle at first, and persistent where intended. Avoid random room swaps on every flick, mandatory repeated toggling, forced flashes, and changes that trap the player. A first small original proof of concept may be included in U003/U004 if the core slice is sound. Larger supernatural events remain for later milestones.

## 8. Manifestation (Established direction)

At first Claire cannot reliably affect living-world objects. Through rising emotional intensity (fear, anger and desperation), she gradually gains influence:
1. Small vibrations or tremors, barely enough to be noticed.
2. More purposeful manipulation of suitable objects.
3. Strong poltergeist-style displacement or shove.
4. Overwhelming power that can escape her control.

Involuntary overloads occur when emotional intensity rises too far, too quickly. They are distinct from deliberate interactions. Family responses and physical consequences matter; do not treat them as disconnected visual effects.

**Proposed implementation:** track long-term manifestation capacity separately from immediate emotional pressure and control stability. Use authored milestones for capacity, contextual triggers for pressure and a recovery period/cooldown for stability. Telegraph the build-up through small disturbances, auditory tension and Claire's reactions. Avoid a mandatory visible RPG meter, random constant disturbances, or a button that simply spawns a scare. The exact input, readable feedback, unlocks and whether intentional powers can be used freely are open.

### Approved overload events
| Event | Claire's experience | Consequences in the family's world |
| --- | --- | --- |
| Spiders | Claire's own spider phobia manifests as a swarm; she screams | An apparent scream from Emily's room; father urgently runs upstairs to investigate |
| Shattering lightbulbs | Sudden startling break and loss of light | Bulbs physically break in both realities. Father fetches a replacement from the shed and changes it; Claire may see the floating bulb and hear installation |
| Sudden cold | Rapid cold, potentially frost or breath effects | Thermostats are repeatedly adjusted; father mutters that the temperature should already be high enough |
| Door disturbance | Doors suddenly slam or become difficult to open | Family responds, particularly father attempting to reach or reassure Emily; temporary obstruction rather than permanent softlock |
| Ornament | Christmas ornament vibrates faster and faster until it shatters | An indistinct call from Emily prompts Dad to investigate; if Claire reaches the scene she witnesses the break, otherwise hears the sound and response |
| Running taps | Unexpected taps open, unsettling running-water sound | Father turns them off before overflow becomes substantial; no flooded floor or expensive whole-room wetness simulation |
| Scream | A powerful vocal manifestation pierces both realities | House trembles, Emily's apparent presence reacts, father may recognize something of Claire; potential late turning point |

Events should feel authored, escalate at different times and be observable from multiple positions. Do not repeat the same major scare so often it loses meaning. Family reactions happen even when Claire is absent. Consequences persist logically, and repairs are part of family life.

## 9. Supernatural phenomena

### Mirrors (Established)
Mirrors do not reflect Claire or behave like normal mirrors. They act as impossible windows into the outside forest. Common views may simply be the dark snowy trees. On occasion shadows roam within these views. Another variation briefly shows the exterior of the cabin looking in through a window into the room Claire currently stands in, from an angle where Claire is absent. A silhouette is visible inside that room; the player may naturally turn around, find no obvious figure, and look back at the mirror for a carefully staged scare. Preserve player control of looking; do not force the camera to complete the sequence.

Use the unsettling view mismatch to reinforce the two realities. Keep the majority of mirror moments quiet; make the special encounters rare enough to matter. Render alternate camera views economically and only when needed. Do not revive expensive always-active real-time mirrors or accidentally render Claire's body.

The mirror's exterior view must be live, not a photograph or fixed video plane: perspective responds to Claire's viewpoint and actual trees, fog and aurora move in the view at the intended nighttime exposure. Render selectively according to visibility and graphics settings.

### Shadows (Established)
These are primarily black, surface-bound silhouettes roaming on walls, ceilings, tree trunks or snow, accompanied by agonized moaning and spatial movement. They stay near edges and retreat into deep shadows. They should feel like something wrong with a surface or its lighting rather than literal black 3D people running around. Never reuse the previous conspicuously humanoid shadow models. No motion detector.

**Proposed implementation:** project original irregular moving silhouettes through surface-aligned decals, masks or similarly inexpensive methods; manage occlusion, corners, scale and transitions without making them look like stickers or sprites pasted in midair. Give them subtle, irregular motion and believable sound; briefly glimpsed figures disappearing into darkness are often stronger than a prolonged direct view. The shadows' origin, motives and link to Claire remain open.

### Haunting events (Established, U004 R2)
The house is active more often than before, with quiet stretches between events. Each event has eligibility rules and does not repeat itself soon. Developer tools can play every one of them without touching progress.
- **Escalating footsteps:** overhead steps that go from light to slow to stomping, with creaks. Door sounds match the doors that actually move.
- **The knock:** from Act II, on a closed interior door near Claire while she moves about. Opening that door ends it.
- **Passing shadows:** surface-bound arms travel along floors and walls on authored routes, then go into a wall, up through the house or down beneath it.
- **The garage:** the first time Claire goes all the way into the garage, its door is open, a dog barks somewhere inside, and the door slams when the barking ends. There is no dog.
- **The window:** looking out of an upstairs window for a moment, a dark figure rises outside it. When it is gone, something whispers behind her.
- **The snowman:** outdoors, under stress, the snowman she is looking at comes after her, gliding, and bursts into snow when it reaches her. Later it is back in its place.

### Stress and what Claire sees (Established, U004 R2)
A hidden stress value rises with frights and with distance into the fog, and falls slowly with calm. It shows only through the picture: vignette, film grain, colour and a slow breathing at the edges. No chromatic aberration, blur or camera shake. Drifting dust in the light, and the faint personal light, remain.

### Sleep paralysis (Established)
During one night, the husband wakes unable to move and sees a shadow resembling Claire standing in the doorway. He hopes it is simply Claire returning and tries to talk to her. Claire can hear and answer but he cannot hear her normal reply. When the paralysis passes, his perception changes again. A rare exception to the usual invisibility rule, delivered through his voice, environment and an intentional sequence, not a visible human model or a disconnected sleep-paralysis minigame. Exact timing remains open.

### Secret basement (Established)
The family and Claire gradually discover a hidden basement beneath/associated with the cabin. It is integral to the central mystery. Foreshadow it through believable environmental clues, family investigation and/or contradictory perception before opening access. It should feel like part of the cabin, not the hospital basement or another portal world. The nature of the basement, how access opens and what really happened there are open.

## 9a. Journal and chapters (Established, U004 R2)
Claire keeps a handwritten journal (J or the gamepad View/Select button). It records things she has noticed, with the time she noticed them and a pencil sketch, never conclusions and never the truth about her death. An entry she later understands better gains a short "Later:" line. A pencil sound and a brief "She writes something down" note mark new entries. The journal is saved with the game.

Chapter titles (I Morning, II The Holiday, III Afternoon Light, IV Dusk, V The Long Evening) appear in an ivory serif when a chapter begins, then sit small in a corner. They can be turned off in Settings.

## 10. Narrative progression

The following act structure is **proposed**; only the underlying premise and key events are established; the ending must be reconsidered in light of both adults being dead. Treat the stages as progression of tension rather than fixed days or exact ordering.

| Act | Claire | Family | Possible beats |
| --- | --- | --- | --- |
| I — Absence | Assumes she is alive; tries to find and speak to loved ones | Thinks Mum has driven into town; continues vacation routine | Listen to breakfast/holiday plans, note missing car, clock anomaly, first eerie mirror |
| II — Neither seen nor heard | Ordinary contact repeatedly fails; first deliberate small influence | Concern grows as Claire fails to return; Daniel shields Emily | Dad resets appliance clock; outside exploration returns to cabin; private grief |
| III — Disturbance | Emerging power becomes frightening; first overloads | Strange incidents start disrupting the home | Ornament/taps/cold/spiders/bulbs; repair routines; exhaustion; shadows, sleep paralysis |
| IV — The hidden truth | Increasingly understands her death and begins questioning Daniel's reality | Daniel discovers contradictions in his routine and Emily's apparent presence | Secret basement clues, manifestations, evidence of both adults' deaths |
| V — Departure (proposed) | Desperately wants to reconnect; may lose control | Daniel may attempt to leave with Emily as part of his perceived reality | Possible catastrophic manifestation and quiet aftermath; true events and Emily's fate remain open |

Let the evidence build from incomplete hints to readable truths. Do not reserve the entire explanation for a final twist. The game must continue to be intelligible even when the player figures out Claire's death early. Her emotional response and the consequences for her loved ones then carry the horror. Avoid assigning the family malicious motives without an explicit narrative decision.

**Proposed final image:** the cabin is silent after the catastrophe, with no family conversations or footsteps. A familiar analogue clock continues ticking. The precise ending, whether Claire and Daniel finally understand what happened to them, and how the title ultimately relates to the story are for later approval.

## 11. Technical design guidance (Proposed unless stated)

Use the existing Unity project, HDRP and Steam Audio; maintain repository conventions, supported Unity version, build/reporting scripts, Git LFS and asset attribution. Reuse high-quality U000 cabin and woodland assets where suitable. Inspect the present implementation before deciding whether to refactor or replace builders; keep historically released content in version control.

Suggested systems, not mandatory class names:
- **Property world:** authoritative doors, fixtures, clocks, interactables, physical object state and exploration bounds.
- **Family simulation:** invisible actor transforms, navigation/pathfinding, activity scheduler, room/door affordances, interactions and sequenced conversations.
- **Narrative director:** authored story gates, scheduled and reactive incidents, dialogue priority, essential clue availability, progression.
- **Claire perception:** lighting/visibility distinctions, player audio, mirror views, forest return effect.
- **Manifestation director:** capacity, intensity, event eligibility, reactions and persistent consequences.
- **Audio dialogue service:** per-speaker spatial origin, distance/occlusion, priority/interrupts, subtitle audibility, avoiding redundant chatter and voices from unloaded objects.

Prefer a single continuous compact property over memory scenes and portal transitions. Load only what is needed; avoid constant mirror rendering, costly hidden effects, repeated per-frame searches and unintended audio emitters. Save and restore narrative progress, meaningful object state and family schedule coherently. Keep New Game / Continue, basic input and interaction prompts, subtitles and meaningful graphics settings including a conservative Performance mode for laptop playtesting. Keep developer tools out of normal play. An opt-in cheat/debug menu enabled in Settings must show the current in-game time/date and story stage, allow advancing or setting time, pausing time, advancing story and triggering implemented events coherently. Optional useful diagnostics include Daniel's location/activity and the forest counter.

Don't add expensive paid assets, change Unity/HDRP configuration, or consume an unapproved new voice budget simply to implement a proposal. Use existing or appropriately licensed free assets, prioritizing cohesive visuals and sound over asset quantity.

## 12. Proposed development roadmap

These are candidate commissions, not a request to execute all of them. Owner approves each.

| Milestone | Focus | Playable result |
| --- | --- | --- |
| U003 — The Isolation | Rescope the environment; dark snowy cabin, garage/shed, forest, aurora, fog and soft forest return | A small believable property that already feels like horror |
| U004 — The Living and the Dead | Invisible Daniel simulation, Emily memory cues, first narrative sequence, voices, clocks, doors, spatial audio and differing lighting perceptions | Claire hears Daniel's apparent family routine and Emily's faint memory traces; first attempts at contact and clock anomaly |
| U005 — Manifestation | Influence progression and seven overloads, authored family reactions and repairs | Claire can affect the real household; tension becomes consequential |
| U006 — The Other Side | Original surface shadows, impossible mirrors, sleep-paralysis scene, secret basement discovery | Supernatural mystery intensifies coherently |
| U007 — The Departure | Complete narrative arcs, reveal and tragic finale | Playable full story from opening through ending |
| U008 — Refinement | Playtest-driven pacing, graphics/audio, performance, accessibility and release preparation | Polished cohesive horror experience |

Recommend commissioning U003 and U004 together as the first vertical slice, so the property is tested with the actual emotional premise, not as another empty art showcase. Include a short opening in the cabin, family initially discussing Mum and the missing car, ordinary routines, reciprocal unheard calls, appliance-clock interaction, and a private moment of the father's worry if pacing allows. A small preview mirror or forest anomaly may tease later work without attempting the full supernatural suite. Leave basement answers, full overload catalogue and finale until their milestones.

Acceptance should center on a human playtest: is the space credibly dark, compact and navigable; does the forest create disorientation rather than feel bugged; does the family sound as if it actually lives there; do unheard responses make narrative sense; can the player follow the story; do sounds and subtitles agree? Verify compilation and a Windows build, report what was actually checked and unresolved issues. Avoid spending most of a creative iteration on broad automated tests or exhaustive benchmarking instead of the playable experience.

## 13. Retired concepts

Do not build the following into the active redesign:
- Hall of Memories, numbered memory doors, puzzle rooms, portals, manuscript fragments, author/typewriter and Claire-as-fiction plot.
- Hospital ward, elevator-to-hospital-basement, burn victims, clown/carnival, height/balancing challenge and unrelated horror experiments.
- Old mannequin encounters, detector-based shadow-hunting or old humanoid shadow models.
- Memory-completion score, memory-floor advancement/failure loops or an old stress-loss condition.

Preserve prior branches/releases and reusable production assets. Spiders, forests, impossible mirrors and sleep paralysis survive only in their newly defined narrative roles.

## 14. Open decisions

Before the relevant milestone, discuss with the owner:
- Final ages and approved Daniel/Emily audio references and generation budget; Emily's dialogue remains minimal.
- How both adults died, who or what was involved, why the car is missing, and whether Emily survived or is also dead.
- The basement's history, contents and relation to both adults' deaths; what the family knows and when.
- The nature of the shadows and whether they threaten, warn, or echo Claire's condition.
- The precise act length, days/nights and clock time scale; opening scene and exact pacing.
- How Claire gains and deliberately uses manifestation, overload feedback and the exact boundary of her influence.
- Reconceive the ending around both adults already being dead and Emily's unknown fate; no alternate endings or specific failure mechanic approved.
- Exact property layout, level boundaries, interaction/UI design and target playtime.

These questions do not block U003 environment work or the first believable family-life slice once its commission is approved. Do not invent final answers merely to fill the document.

## Revision history
- 1.4 (2026-12-21): U004 Refinement 2, "The Illusion of Home": upper floor becomes the parents' bedroom with a dormer nook; guest room downstairs; Scandinavian panel doors, textiles, clutter and abandonment; foggier nights; haunting events (knock, shadows, garage, window, snowman, escalating footsteps); stress-driven picture; journal and chapter titles. See U004_REFINEMENT_2.md.
- 1.3 (2026-12-20): Replaced forest steering with fog-concealed relocation of the existing cabin and escalating refusals; added opt-in testing/cheat menu, a very faint short-range Claire-only personal light, live impossible mirror views, and an original musical theme direction. See U004_REFINEMENT.md for playtest findings.
- 1.2 (2026-12-20): Closer cabin menu/start composition; significantly darker default atmosphere; complete detector removal; rare light-switch-triggered environmental anomalies.
- 1.1 (2026-12-20): Both parents are already dead. Consolidated the family to one daughter, Emily; minimal intelligible dialogue, faded memory replies and Daniel's apparently normal responses. Reopened the ending and Emily's actual fate.
- 1.0 (2026-12-20): Consolidated the owner's cabin-haunting redesign and recorded proposed roadmap, implementation guidance and unresolved story questions; supersedes U002's creative direction.

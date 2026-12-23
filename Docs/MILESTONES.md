# Milestones

The owner approves milestones in conversation; this file only records them. Conventions: `.frogbox/docs/CONVENTIONS.md`.
Statuses: Proposed -> Approved -> In progress -> Delivered -> Accepted (or Rejected / Parked).

## Current

### Bring Claire to Life - character feasibility prototype
- Branch: `prototype/claire-character` (from `milestone/u004-refinement-2`; not merged). A prototype, not a story milestone and not a release.
- Status: Delivered 2026-12-23 for the owner's playtest: local build `C:\FrogBox\Builds\UnwrittenMemories\ClairePrototype`. Awaiting feedback.
- Scope: Claire as a physical person in the existing cabin: Elena 9 HD (Genesis 9) with the owner's fixed configuration, first and third person on V, eleven expressions, blinking, eye tracking, lip-sync groundwork, natural movement, developer controls, a local Windows build. Details: `Docs/CLAIRE_PROTOTYPE.md`.
- The canonical rule that Claire has no visible body is lifted for this prototype only.
- Out of scope: story, horror events, layout, controls and graphics settings of the game; alternatives to the configuration; purchases; any distribution. Daz content stays local and out of Git.
- Acceptance: the owner plays the local build and judges both views, face, movement, clothing and hair.

### U004 Refinement 2 - The Illusion of Home
- Branch: `milestone/u004-refinement-2` (from `milestone/u004-refinement`; not merged into `main`). Not U005: no new story.
- Status: Delivered as pre-release `u004-r2` (version 0.3.2-U004-R2) for developer playtesting. Not creatively approved or accepted yet.
- Scope: the 16 sections of `Docs/U004_REFINEMENT_2.md`.
- Decided with the owner: the upper floor is a proper parents' bedroom, a little more luxurious; Claire wakes there and Daniel sleeps there; the downstairs bedroom became the guest room. ElevenLabs: up to 4,000 credits, sound effects only, no new voices (1,506 used).
- The hidden room is the locked cupboard under the stairs. The developer tools can unlock it for a look and restore the lock, with no story consequence.
- Checked: see the release notes.

### U004 Refinement (R1)
- Branch: `milestone/u004-refinement` (from U003/U004; not merged into `main`). Not U005: no new story.
- Status: Delivered as pre-release `u004-r1` (version 0.3.1-U004-R1) for developer playtesting. Not creatively approved or accepted yet.
- Scope: the 35 playtest observations in `Docs/U004_REFINEMENT.md`.
- Forest: `World/Forest.cs`, a small state machine (Home, Ahead, Seen, Taken), tunable in the Inspector and, for distances, in the developer tools. Nothing turns or moves the player, except the fall in the final death. Beyond 66 m in closed fog the whole property (house, yard, lake, woods, family, paths, sounds, Steam Audio geometry) moves as one rigid piece to 72 m ahead of her; the ground and trees around her stay. A refusal counts only after the house has really been in view. Going indoors, or five seconds at the door, forgets the count. Continue and retry begin by the house.
- Decided here, open to change: a weak lamp on the back wall, because the returned house must show a light from any side; 3/4/5 refusals for the line, the pressure and the death.
- ElevenLabs: 547 credits (Claire's forest line, shadow and snow sounds). Music generation was not permitted for the key, so the theme was composed and synthesised locally with `Tools/compose_theme.py`, at no cost. Replace `theme_main_1`, `theme_broken_1` and `theme_close_1` to change it.
- Checked: see the release notes.

### U003 + U004 - The Cabin Haunting (one commission)
- Branch: `milestone/u003-u004-cabin-haunting` (from `design/cabin-haunting`; not merged into `main`).
- Status: Delivered as pre-release `u004` (version 0.3.0-U004) for developer playtesting. Not creatively approved or accepted yet.
- Scope: `Docs/U003_U004_COMMISSION.md`, on the canonical design in `Docs/GAME_DESIGN.md`.
- Built: a new start. One snowbound cabin (about 11.6 x 8.4 m on two floors, some 175 m2), a separate toolshed and garage without a car, a porch, a frozen lake shore and dense snowy woods under a moving aurora. Claire wakes in it and the family is heard living in it: Daniel and Emily walk real paths through the rooms, open doors, move a plate, a mug and chairs, and never see her.
- The evening: waking, breakfast, the hall light they disagree about, the drawing, the untouched plate, the microwave clock, Daniel alone in the toolshed, steps overhead while he is audibly outside, lost time, and the porch light left on for her. Afterwards the household goes on living by the clock. It waits for the player, but not for ever.
- The forest has no wall: walking away from the house brings her back to it. The open water is the only edge.
- Light switches: two people can disagree about a lamp. One prototype of a switch that changes the room (her chair, in the living room, late in the evening).
- Left open on purpose: Emily's fate, how the parents died, the car, what is under the house, the ending. The cupboard under the stairs is the reserved place for a way down; it is locked and unexplained.
- Removed: the Hall of Memories, hospital, experiments, Shadows of Death, the motion detector, the manuscript story, and 1,001 files of assets only they used. All of it remains in the `u000`-`u002` history and releases.
- ElevenLabs: 9,034 credits, 273 clips (`Docs/audio_u003_manifest.csv`). Approved voices for Claire, Daniel and Emily.
- Checked: see the release notes. Not checked: a full real-time playthrough by hand, and performance on a gaming GPU.

## Earlier

### U002 - The Unwritten Life
- Branch: `milestone/u002-the-unwritten-life` (from U001, not yet merged).
- Status: Delivered 2026-12-18. Pre-release `u002` (version 0.2.0-U002, includes the Shadows of Death expansion) published 2026-12-18 for developer playtesting; not creatively approved or accepted yet. Not merged into `main`.
- Scope (owner brief): turn the experiments into one psychological horror story about Claire as a character in an unfinished novel. Five stages, from "something is wrong" to "she tries to change it". The Hall is the author's drafts and the cabin is the sanctuary. A roadmap for the whole game, with the opening chapter playable.
- Built: Chapter One "The First Draft". Twelve fragments (typed pages, the author's notes, photographs, a card) read in a paper reader and kept in a manuscript at the cabin desk. Stages are unlocked by what she finds. Doors 4711, 4712, 4713 and 4715 are written; door 5224 opens after the chapter. A new quiet memory, E12 Sunday (door 4712; draft A and draft B; a garden that ends in white paper). The cabin changes as the story moves on. The typewriter climax and chapter card. Continue and New Game in the main menu. Plan: `Docs/STORY.md`.
- Out of scope: Chapters Two to Four (planned only), new combat, inventory or puzzles.
- ElevenLabs: 2,364 credits used (57 takes). Total since U001 11,294 of the 15,000 authorised.
- Build required: yes (Win64).

### U001 - Horror Experiments
- Superseded as the active milestone by U002; U002 keeps all of it.
- Branch: `milestone/u001-horror-experiments` (from U000, tag `u000`).
- Status: Delivered 2026-12-16 (pre-release `u001`); owner to confirm acceptance.
- Scope expansion 2026-12-18, Shadows of Death (owner brief): persistent near-black figures that hold to walls, ceilings and corners (Watcher, Stalker, Mimic, Intruder, Hunter); a handheld violet motion detector (Q raise, right mouse focus); encounters without combat (whisper, silence, distortion, seizure, rush, false reading, rearrangement, blackout, expulsion to the Hall); reusable via `ShadowSites` and shown in the Hall, the Woodland, the Hospital Room and a new showcase scene E11 Shadow Lab; F8 developer console. Status: built 2026-12-18, released inside pre-release `u002`; awaiting owner playtest.
- Scope: ten separate horror experiments, each its own scene, reached from the Environment Showcase and from the Hall's numbered doors: Sink (4718), Carnival (4712), Burn Ward (5224), Walking Cane (4714), Mannequin Maze (5213), Balancing Act (4716), Drowning (6012), Sound Maze (6017), Sleep Paralysis (4713), Forest (4715). Restart and return to the Hall from the pause menu.
- Out of scope: puzzles, inventory, stress, narrative links between experiments, progression.
- ElevenLabs budget: 15,000 credits. Used: 8,930 (6,939 before the Shadows of Death expansion).
- Build required: yes (Win64), GitHub release.
- Notes: the forest experiment reuses the U000 woodland without an APV bake (its probe volume lives in the shared woodland root); the mannequin dust is CPU-instanced meshes plus local volumetric fog rather than VFX Graph (no package change).

### U000 - The Atmospheric Foundation
- Branch: `milestone/u000-atmospheric-foundation`; pre-release `u000` published 2026-12-15.
- Status: owner to confirm (Delivered / Accepted).
- Scope: woodland cabin, Hall of Memories, abandoned hospital room.

<!-- Template - copy above this comment when a milestone is approved:
### M001 - <title>
- Status: Approved (YYYY-MM-DD)
- Target version: 0.1.0
- Scope:
- Out of scope:
- Acceptance (owner tests):
- Build required: no | yes (Win64)
-->

## History

| ID | Title | Status | Version | Date | Notes |
| --- | --- | --- | --- | --- | --- |

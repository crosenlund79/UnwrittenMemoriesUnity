# Milestones

The owner approves milestones in conversation; this file only records them. Conventions: `.frogbox/docs/CONVENTIONS.md`.
Statuses: Proposed -> Approved -> In progress -> Delivered -> Accepted (or Rejected / Parked).

## Current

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

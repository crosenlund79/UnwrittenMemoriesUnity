# Milestones

The owner approves milestones in conversation; this file only records them. Conventions: `.frogbox/docs/CONVENTIONS.md`.
Statuses: Proposed -> Approved -> In progress -> Delivered -> Accepted (or Rejected / Parked).

## Current

### U001 - Horror Experiments
- Branch: `milestone/u001-horror-experiments` (from U000, tag `u000`).
- Status: Delivered 2026-12-16 (pre-release `u001`); owner to confirm acceptance.
- Scope: ten separate horror experiments, each its own scene, reached from the Environment Showcase and from the Hall's numbered doors: Sink (4718), Carnival (4712), Burn Ward (5224), Walking Cane (4714), Mannequin Maze (5213), Balancing Act (4716), Drowning (6012), Sound Maze (6017), Sleep Paralysis (4713), Forest (4715). Restart and return to the Hall from the pause menu.
- Out of scope: puzzles, inventory, stress, narrative links between experiments, progression.
- ElevenLabs budget: 15,000 credits. Used: 6,939.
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

# Backlog - deferred, not approved

Findings recorded during approved work. An entry here is never permission to implement it.

| Date | Observation | Context |
| --- | --- | --- |
| 2026-12-16 | Unity 6000.7 Editor: after a script domain reload, the GPU Resident Drawer sometimes renders magenta/black ("A BatchDrawCommand was submitted with an invalid Batch, Mesh, or Material ID"); restarting the Editor clears it. | U001 verification |
| 2026-12-16 | `HDRenderPipelineGlobalSettings.asset` and several ProjectSettings files were already modified in the working copy before U001 (rendering-layer list emptied); left uncommitted for the owner to review. | U001 recovery |
| 2026-12-16 | E10 Forest has no Adaptive Probe Volume bake: the woodland probe volume sits under the shared "Nature" root that the bake disables. A forest-specific volume would improve indirect light. | U001 |
| 2026-12-18 | Shadows of Death are not placed in E10 Forest, to leave that experiment as it was; the Woodland haunt stands in for the forest. Adding `EnvironmentId.Forest` to `ShadowSites` would enable it. | U001 Shadows of Death |
| 2026-12-18 | Shadow poses, detector hold and pacing were tuned from a handful of Editor screenshots only; their timings (dread rise, encounter frequency) need owner playtesting. | U001 Shadows of Death |
| 2026-12-18 | Story pacing was checked by jumping between stages with a script, not by a full playthrough. The thresholds (stage 2 after four fragments plus the family photo, stage 3 after the candles page plus two door pages) need owner playtesting. | U002 |
| 2026-12-18 | U001 was never merged or tagged after its Shadows of Death expansion; U002 branches from it. | U002 |
| 2026-12-18 | The Carnival experiment (formerly door 4712) is reached only from the showcase now; Sunday took its door in the story. Chapter Three plans a new home for it. | U002 |
| 2026-12-18 | Sunday's mother and father are heard, never seen: no rigged human models in the project. The photographs use the mannequins with blurred heads. | U002 |
| 2026-12-18 | Story-mode saves: Continue resumes at the Hall or the cabin, not inside a memory; leaving a memory mid-way restarts it next time. | U002 |

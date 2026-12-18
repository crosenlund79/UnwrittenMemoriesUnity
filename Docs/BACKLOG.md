# Backlog - deferred, not approved

Findings recorded during approved work. An entry here is never permission to implement it.

| Date | Observation | Context |
| --- | --- | --- |
| 2026-12-16 | Unity 6000.7 Editor: after a script domain reload, the GPU Resident Drawer sometimes renders magenta/black ("A BatchDrawCommand was submitted with an invalid Batch, Mesh, or Material ID"); restarting the Editor clears it. | U001 verification |
| 2026-12-16 | `HDRenderPipelineGlobalSettings.asset` and several ProjectSettings files were already modified in the working copy before U001 (rendering-layer list emptied); left uncommitted for the owner to review. | U001 recovery |
| 2026-12-16 | E10 Forest has no Adaptive Probe Volume bake: the woodland probe volume sits under the shared "Nature" root that the bake disables. A forest-specific volume would improve indirect light. | U001 |
| 2026-12-18 | Shadows of Death are not placed in E10 Forest, to leave that experiment as it was; the Woodland haunt stands in for the forest. Adding `EnvironmentId.Forest` to `ShadowSites` would enable it. | U001 Shadows of Death |
| 2026-12-18 | Shadow poses, detector hold and pacing were tuned from a handful of Editor screenshots only; their timings (dread rise, encounter frequency) need owner playtesting. | U001 Shadows of Death |

# Backlog - deferred, not approved

Findings recorded during approved work. An entry here is never permission to implement it.

| Date | Observation | Context |
| --- | --- | --- |
| 2026-12-16 | Unity 6000.7 Editor: after a script domain reload, the GPU Resident Drawer sometimes renders magenta/black ("A BatchDrawCommand was submitted with an invalid Batch, Mesh, or Material ID"); restarting the Editor clears it. | U001 verification |
| 2026-12-16 | `HDRenderPipelineGlobalSettings.asset` and several ProjectSettings files were already modified in the working copy before U001 (rendering-layer list emptied); left uncommitted for the owner to review. Resolved 2026-12-18: their content matched the commits (line endings only). The real changes that remained (lightmap encoding High, HDRP motion-vector pass on three shrubs, audio metas from `ImportRules`) were committed for the `u002` release. | U001 recovery |
| 2026-12-18 | `ImportRules` makes every "prepared" clip non-mono. `lake_lap_loop` is the only stereo clip used as a positioned Steam Audio source and is now forced mono by name; a stereo world clip added later needs the same care. | U002 release |
| 2026-12-18 | Build warnings: obsolete `FindObjectsSortMode` in ShadowHaunt/ShadowEncounter, unused locals in Perception and Viewfinder. Harmless today. | U002 release |
| 2026-12-16 | E10 Forest has no Adaptive Probe Volume bake: the woodland probe volume sits under the shared "Nature" root that the bake disables. A forest-specific volume would improve indirect light. | U001 |
| 2026-12-18 | Shadows of Death are not placed in E10 Forest, to leave that experiment as it was; the Woodland haunt stands in for the forest. Adding `EnvironmentId.Forest` to `ShadowSites` would enable it. | U001 Shadows of Death |
| 2026-12-18 | Shadow poses, detector hold and pacing were tuned from a handful of Editor screenshots only; their timings (dread rise, encounter frequency) need owner playtesting. | U001 Shadows of Death |
| 2026-12-18 | Story pacing was checked by jumping between stages with a script, not by a full playthrough. The thresholds (stage 2 after four fragments plus the family photo, stage 3 after the candles page plus two door pages) need owner playtesting. | U002 |
| 2026-12-18 | U001 was never merged or tagged after its Shadows of Death expansion; U002 branches from it. | U002 |
| 2026-12-18 | The Carnival experiment (formerly door 4712) is reached only from the showcase now; Sunday took its door in the story. Chapter Three plans a new home for it. | U002 |
| 2026-12-18 | Sunday's mother and father are heard, never seen: no rigged human models in the project. The photographs use the mannequins with blurred heads. | U002 |
| 2026-12-18 | Story-mode saves: Continue resumes at the Hall or the cabin, not inside a memory; leaving a memory mid-way restarts it next time. | U002 |
| 2026-12-20 | Rows about the Hall, hospital, experiments, Shadows of Death and the detector describe systems removed in U003; kept for history only. | U003/U004 |
| 2026-12-20 | One switch anomaly is built (Claire's chair). `SwitchAnomaly` takes more as data; more need design approval. | U004 |
| 2026-12-20 | The way to a basement is only reserved (the locked cupboard under the stairs). Nothing is built below. | U003 |
| 2026-12-20 | Indoor light has no baked indirect component: bounce is faked with one soft, shadowless light per lamp. An APV bake could be richer, and needs a decision about build size and bake time. | U003 |
| 2026-12-20 | Summer foliage (ferns, grass, shrubs, moss) is unused in the winter scene but kept for flashbacks or other seasons, if the story wants them. | U003 cleanup |
| 2026-12-20 | Unity's default DirectX 12 device filter refuses cards with under 3.6 GB of video memory, and the build has no DirectX 11 shaders. The game now says so and closes. Supporting such cards would need a filter asset or DX11 shaders (a ProjectSettings decision). | U004 smoke run |
| 2026-12-20 | The development laptop (Quadro P520, 2 GB) can only test builds with `-force-d3d12`, about 13-29 fps on Performance and 3 on High, where its memory overflows. Measure on the RTX machine with `-um-smoke`. | U004 smoke run |
| 2026-12-20 | ElevenLabs music generation needs a permission the project's key does not have. The theme is a local synthesis; a recorded or generated one can replace the three `theme_*` files. | U004-R1 |
| 2026-12-20 | Towards the lake the open water is still the edge of the walk (about 40-46 m from the house, inside clear view). Further out, where the fog has closed, reaching it brings the house round like any other direction. | U004-R1 |
| 2026-12-20 | `WrongMirror` can show any place (`place`), so other viewpoints are possible without new code. Only the forest is used. | U004-R1 |
| 2026-12-20 | `HDRenderPipelineGlobalSettings.asset` is still rewritten by the Editor (a list emptied) and still left uncommitted. | U004 |
| 2026-12-21 | Forest return: the move frame is down to about 37-47 ms in the Editor on the P520 (from 120-250 ms and a 2.7 s hitch); most of what remains is `Physics.SyncTransforms` over ~2,150 tree colliders. Splitting the far forest's colliders off, or not moving them, would remove it. Measure in a player on the RTX machine first. | U004-R2 |
| 2026-12-21 | The hidden room (cupboard under the stairs) only opens onto its own small space; the basement and its story remain U006 work. The developer unlock is for inspection only. | U004-R2 |
| 2026-12-21 | Proximity cloth covers towels and curtains. Coats on the hall hooks are still rigid models; cloth coats would need new meshes. | U004-R2 |
| 2026-12-21 | ElevenLabs: 2,494 of the approved 4,000 R2 credits are unused. | U004-R2 |
| 2026-12-23 | Claire prototype: strand-like hair, motion captured for this character, real lip-sync (timed mouth shapes) and hands that reach for doors and switches would be the next steps if she gets a body in the game. | Claire prototype |
| 2026-12-23 | Claire prototype: Daz content needs Interactive Licenses before any distribution. The licence of each item (Elena 9 HD, Megan hair, brows, trousers, boots) has to be checked one by one. | Claire prototype |

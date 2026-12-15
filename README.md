# Unwritten Memories

A first-person psychological horror game. Claire, a writer alone in a woodland cabin, can no longer tell which memories are hers.

Milestone **U000, The Atmospheric Foundation**: the woodland cabin, the Hall of Memories and an abandoned hospital room.

**Play:** download the Windows build from [Releases](https://github.com/crosenlund79/UnwrittenMemoriesUnity/releases), unzip it, and run `Unwritten Memories.exe`. Headphones recommended. Needs a DirectX 12 graphics card.

| Control | |
|---|---|
| Mouse, WASD | Look, walk |
| Shift, Ctrl or C | Brisk walk, crouch |
| E or left click | Interact |
| Hold Space | Skip the opening |
| Esc, F9 | Pause, performance overlay |

## Working on it

Unity 6000.7.0f1, HDRP. Clone with Git LFS installed, open the folder, and play `Assets/Scenes/Boot.unity`.

- The scenes are built by code in `Assets/Scripts/Editor` (`WoodlandBuilder`, `HallBuilder`, `HospitalRoomBuilder`). **Rebuilding a scene replaces hand edits to it.**
- `Unwritten Memories > Build Windows x64` writes to `Builds/`.
- `"Unwritten Memories.exe" -um-bench <folder>` measures every environment at every preset and saves screenshots.
- [Asset register](Docs/ASSETS.md) · [Memory register](Docs/MEMORIES.md) · [Audio catalogue](Docs/audio_catalogue.csv)

## Performance

Measured in the Windows build at 3440×1440 on an RTX 3070 Ti (8 GB), frames per second:

| | Low | Medium | High | Ultra |
|---|---|---|---|---|
| Forest and lake | 107–182 | 82–120 | 59–90 | 35–60 |
| Hall of Memories | 293–305 | 209–216 | 134–141 | 98–102 |
| Hospital room | 287 | 193 | 126 | 80 |

Presets render about 2.6 million pixels and STP upscales to wider displays. The forest was limited by undergrowth geometry; it now drops to sparse far versions, which halved its GPU cost. Changing preset rebuilds pipeline states, with a hitch of up to a second. Video memory peaks near 7 GB on Ultra at this resolution.

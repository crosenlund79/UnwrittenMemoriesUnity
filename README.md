# Unwritten Memories

A first-person psychological horror game. Claire wakes in her family's cabin in northern Norway, five days before Christmas. Her husband and daughter are in the next room. They are always in the next room.

**Play:** download the Windows build from [Releases](https://github.com/crosenlund79/UnwrittenMemoriesUnity/releases), unzip it, and run `Unwritten Memories.exe`. Headphones are strongly recommended, in a dark room. Needs a DirectX 12 graphics card with at least 4 GB of video memory.

| Control | |
|---|---|
| Mouse, WASD | Look, walk |
| Shift, Ctrl or C | Brisk walk, crouch |
| E or left click | Interact |
| F | Call out |
| Esc, F9 | Pause, performance overlay |

## Working on it

Unity 6000.7.0f1, HDRP, Steam Audio. Clone with Git LFS installed, open the folder, and play `Assets/Scenes/Boot.unity`.

- The cabin scene is built by code: `Assets/Scripts/Editor/CabinBuilder.cs` and its parts (`CabinRooms`, `CabinGrounds`, `CabinFamily`), on the land made by `NatureBuilder`. Menu: `Unwritten Memories > Build > Cabin`. **Rebuilding the scene replaces hand edits to it.**
- The evening itself, what the family does and when, is `Assets/Scripts/World/Evening.cs`. Every spoken line and its subtitle is in `Assets/Resources/Dialogue.txt`.
- `Unwritten Memories > Build Windows x64` writes to `Builds/`.
- `"Unwritten Memories.exe" -um-smoke <folder>` lets a build check itself: pictures, frame rates and errors land in the folder.
- [Game design](Docs/GAME_DESIGN.md) · [Milestones](Docs/MILESTONES.md) · [Asset register](Docs/ASSETS.md) · [Voice and sound manifest](Docs/audio_u003_manifest.csv)

The earlier game (the Hall of Memories, the hospital and the experiments) lives on in the `u000`, `u001` and `u002` branches and releases.

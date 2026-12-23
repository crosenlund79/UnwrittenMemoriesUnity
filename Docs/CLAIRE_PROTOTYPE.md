# Claire: character feasibility prototype

Claire as a physical person in the cabin. Branch `prototype/claire-character`. A prototype for the owner to judge, not a story milestone and not a release.
The canonical rule that Claire has no visible body (`GAME_DESIGN.md`) is lifted for this prototype only. The game itself is unchanged.

## Who she is (fixed; there are no options)
| Part | Asset | Setting |
|---|---|---|
| Body, face | Elena 9 HD, Genesis 9 | Original Elena proportions, every morph at zero |
| Skin | Elena HD | Detail normal maps, subsurface scattering |
| Eyes | "Green" preset (Daz: G9 Iris 09 Forest) | As authored |
| Hair | Megan Straight Hair | Hue 5%, saturation 85%, brightness 55%: deep copper auburn |
| Brows, lashes | Card Brows 06, Genesis 9 Eyelashes | Authored brown; the character lab does not tint them either |
| Clothes | Genesis 9 base shirt, Viking trousers, "Worker" boots | Default colours |

The Worker boots are the only non-Viking shoes exported for Elena, so they are used as the "standard shoes".

## Playing it
The build opens straight in the living room, quiet: no family, no events, nothing saved. It has its own name, so its save and settings are separate from the game's.

| Key | |
|---|---|
| V | First or third person |
| Mouse wheel, Q, hold Alt | Third person: distance, other shoulder, look at her from all sides |
| T | Sit on the nearest seat (armchair, sofa, hall bench), stand up |
| F7 | Claire's developer panel: expressions and intensity, single face shapes, speech, movement on the spot, fixed looks, places, lamps, and "let the evening begin" |

All other keys are the game's own. "Return to the menu" leads to the ordinary menu; from there the whole story can be played with the body present.

## How it is made
1. `python -I Tools/claire/stage_claire.py <naughty repo> <this repo>` copies Claire's meshes from the local Naughty export (read-only) and packs HDRP textures into `Assets/DazLocal/Claire`.
2. Unity menu `Unwritten Memories > Claire prototype > 1 Build Claire`: avatar, materials, meshes, prefab.
3. `> 2 Build the test scene`: a copy of the cabin scene with Claire under the player.
4. `ClaireBuilder.Player(folder)`: the Windows build. It changes the product name only while it builds.

**`Assets/DazLocal` is git-ignored and must stay so.** It holds proprietary Daz content, licensed for private prototyping only. Distribution needs Interactive Licenses. Without the folder the project compiles and the game builds as before.

Code is in `Assets/Scripts/Claire`: `ClaireMotion` (walking, turning, sitting), `ClaireFace` (expressions, blinking, lids), `ClaireLips` (speech), `ClaireHair`, `ClaireCorrectives` (joint shapes), `ClaireView` (cameras), `ClairePanel`, `ClaireStage`, `ClaireCheck`. `Motion/` is reused from Naughty.

`"<exe>" -claire-check <folder>` makes the build test itself and leaves pictures and `check.txt`.

## Limits and compromises
**Look**
- Hair is game hair: 2,549 ribbons with cut-out edges, not strands. Close up, single ribbons and a jagged hairline and parting show. This is the weakest part of her look. One stray loop on the crown was removed. It sways through eight pulled bones that keep clear of neck, shoulders and chest; single strands do not move by themselves.
- Brows and lashes keep their authored brown. The brow cards have no expressions of their own; each hair follows the skin beneath it.
- In aurora light her skin turns green-grey. That is the scene's own light, not a material fault.
- Skin hidden under clothing is removed (6,389 vertices), so the clothes cannot be taken off.
- Teeth and the inside of the mouth have no darkening of their own.

**Movement**
- The motion is a general CC0 library, retargeted: not motion capture of a frightened woman. The walk is stretched and the jog shortened to fit the game's speeds. Sideways walking reuses the forward walk with turned hips, and there the feet visibly slide (33 cm/s in the build; 0-9 cm/s in every other direction and pace).
- Sitting works on the armchair, the sofa and the hall bench. The dining chairs are too close to the table.
- Hands do not touch doors, switches or objects.

**Face and speech**
- The mouth follows the loudness and brightness of the recorded line, not its words. `ClaireLips.Play` accepts a timed track of mouth shapes for real lip-sync later.
- During the game's scripted moments (waking on the floor, being taken by the snow) no body is shown.

**Views**
- In first person the head, hair and eyes are hidden from the camera but still cast a shadow.
- The mirror shows no Claire. That is the game's design and was left alone.

**Performance**
- Measured only on the development laptop (Quadro P520, 2 GB), which is far below a gaming card. Preset High, 1920x1080, living room: 4.1 frames per second in first person, 3.3 in third person, 4.1 without her body. This shows roughly what she costs (about a fifth in third person), not a player's frame rate. Smoothness of movement has to be judged on a gaming PC.

## Two traps for whoever continues
- Unity's own normal calculation leaves out very small triangles. On this model that hits eyes, teeth, tear line, lashes and brows, which then shine like chrome. `ClaireBuilder.Normals` replaces it.
- `EditorUtility.CopySerialized` onto an existing mesh asset silently kept the old mesh. The builder deletes and recreates the asset, and stops if the file is not what it computed.

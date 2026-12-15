"""Writes Docs/ASSETS.md. usage: python Docs/make_register.py <provenance.json>"""
import json, sys
d = json.load(open(sys.argv[1], encoding='utf-8'))
d['marble_bust_01'] = dict(kind='model', res='2k', authors=['Rico Cilliers'], url='https://polyhaven.com/a/marble_bust_01', licence='CC0-1.0')
o = ['''# Asset register

Everything here is free to use commercially in Unity. Nothing was purchased.

| Source | What | Licence | Notes |
|---|---|---|---|
| [Poly Haven](https://polyhaven.com) | Models, surfaces, sky (full list below) | CC0 1.0 | No attribution required. Credited anyway. |
| Made for this project | Everything in `Assets/Art/Kit`, `Assets/Art/Models/Conifers`, `Assets/Art/Meshes`, custom textures | Project-owned | Built by `Tools/blender` and `Tools/*.py`. The conifers are rebuilt from Poly Haven's `fir_tree_01` and fir saplings. The mirror figure uses the head of `marble_bust_01`. |
| HorrorHospital (Godot) | `Assets/Audio/Legacy`, and `Derived` clips cut from it | Project-owned | See the open question below. Per-file source in `audio_catalogue.csv`. |
| ElevenLabs | `Assets/Audio/Generated` | Commercial use granted to output made on a paid plan | Made on the project's existing account. No extra credits were bought. AI-generated: declare it on the Steam content survey. |
| [Steam Audio 4.8.1](https://github.com/ValveSoftware/steam-audio) | `Assets/Plugins/SteamAudio` | Apache 2.0 | Unmodified. |
| EB Garamond | Font | SIL OFL 1.1 | Licence text beside the font. |
| Special Elite, Astigmatic | Font | Apache 2.0 | |

**Open question.** The old repository says the provenance of the recordings in its `assets/audio/_inbox` is held by the project owner. That includes the ward music and much of the ambience. Confirm those sources before a commercial release.

## Poly Haven

| Asset | Kind | Author |
|---|---|---|''']
o += [f"| [{k}]({v['url']}) | {v['kind']} {v['res']} | {', '.join(v['authors'])} |" for k, v in sorted(d.items())]
open('Docs/ASSETS.md', 'w', encoding='utf-8', newline='\n').write('\n'.join(o)+'\n')

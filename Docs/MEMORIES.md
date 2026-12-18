# Memory register

Design notes only. None of these is implemented. A memory may turn out to be genuine or fiction, and the game records which through `GameState.Memory(id)`. Metadata assets are in `Assets/Data/Memories`.

| ID | Door | Memory | The idea |
|---|---|---|---|
| M001 | 4716 | Balancing Act | A forgiving tightrope. A third of the way across, the floor opens onto an enormous drop to a forest. Falling means vertigo, not punishment. |
| M002 | 4718 | Spider Room | Encounters that escalate. Every interaction means putting a hand somewhere she would rather not. |
| M003 | 5213 | Mannequin Room | They change position only when unobserved. Reflections and small sounds give them away. |
| M004 | 5224 | Burn Room | Fire, smoke, muffled screaming, and a covered figure. |
| M005 | 6012 | The Drowning | Rising water, confined spaces, submersion. |
| M006 | 6017 | Sound Room | A near pitch-black maze found by ear: whispers, children crying and laughing, and a cheerful clown: "Beep beep, Claire!" |
| M007 | 4713 | Sleep Paralysis | An unfamiliar bedroom. She cannot move. Something unseen comes closer. |
| M008 | 4712 | The Carnival | Lights outside a window; a balloon; something behind her. |
| M009 | 4714 | The Walking Cane | A cane, and everyone running for the doors. |
| M010 | 4715 | The Forest | A day in the woods that ends too soon; a mirror in a shed. |

U001 built each of these as a standalone experiment (`Assets/Scripts/Core/Experiments.cs`).
4711 leads to the abandoned hospital room.

## In the story (U002)
In Story mode the Hall's doors lead to the author's drafts (`Chapter.Door`); the showcase still reaches every experiment as before. Plan: `Docs/STORY.md`.

| Door | Story mode | Chapter |
|---|---|---|
| 4711 | Hospital room: an alternative opening | One |
| 4712 | **Sunday** (E12), her birthday, drafts A and B. Replaces the Carnival on this door in the story | One |
| 4713 | Sleep paralysis: "not decided" | One |
| 4715 | Forest: "start again" | One |
| 5224 | Burn ward: opens after the typewriter; "It said I would come here" | Two |
| others | Unwritten (locked; "Not yet") | Two to Four |

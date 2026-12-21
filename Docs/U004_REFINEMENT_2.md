# U004 Refinement 2 — The Illusion of Home

**Base:** U004 refinement build, pre-release `u004-r1` (0.3.1-U004-R1).  
**Branch:** `milestone/u004-refinement-2`, from `milestone/u004-refinement`.  
**Canonical design:** `Docs/GAME_DESIGN.md` (updated to revision 1.4 with this commission).  
**Authorization:** owner launch prompt, 2026-12-21. One combined scope: environment, atmosphere, gameplay, audio and narrative refinement. Preserve working functionality, story direction, performance settings, Steam Audio, the save system and established secrets.

**Owner decisions during the commission (2026-12-21):** up to 4,000 ElevenLabs credits for sound effects (no new voices). The upstairs room with the small bed, boxes and gnome becomes a proper parents' bedroom, a little more luxurious than the other rooms. Claire wakes, and Daniel sleeps, there; the former downstairs bedroom becomes a guest room.

## 1. Movement and environment
- Smooth step-up onto the outside deck, over thresholds and up inclines of about 20 cm: no jumping, no sticking.
- Much lower outdoor visibility. The forest is claustrophobic and hard to navigate. Natural atmospheric fog, no visible rendering cut-off. Ordinary outdoor fog stays distinct from the far denser forest-escape fog.
- No seams or hard vertical cut-offs in the aurora; seamless animation.
- Keep the lake. The boat and small bridge may go if they complicate relocation.

## 2. Cabin relocation
Never rotate, redirect or teleport Claire. Move the existing property ahead of her inside dense fog, without destroying or recreating it. Prepare terrain, vegetation, lighting and collision changes in advance; no loading jitter or frame spikes. Foundations, entrances, deck, shed and terrain align. Keep the lake-facing orientation where practical. Preserve household, doors, lights, props, progression and events, the repeated-return warning and the death sequence.

## 3. Asset and placement corrections
Shed workbench lamp faces the work area. Dining candelabra scale, candles and emitters. Window bench clear of curtains. Cupboard items out of shelves and dividers. Believable toothbrushes. Rubber duck in the tub or on its rim. Natural bathroom towels. Curtains clear of frames and sills. Bathroom and storage switches on the accessible side of their doorways; every switch unobstructed by doors and furniture. Audit every prop for floating, embedding, scale and contact.

## 4. Doors and cloth
Traditional Scandinavian recessed-panel doors, muted paint contrasting with the log walls, in the house; rustic doors stay on outbuildings. Existing interactions and supernatural events are kept. Every door's arc is checked: no door passes through another door, furniture, wall or Claire; obstructed doors stop naturally.
Localized cloth for hanging towels, curtains and, where practical, coats: hangs under gravity, reacts softly to Claire, folds, sways and settles, never stiff, bouncy or clipping, still without influence, simulated only near Claire.

## 5. Interior visual diversity
Less monochrome brown: muted cream, sage green, Nordic red, woven textiles, contrasting woods, restrained lighting variation. Hallway: woven runner, varied winter clothing, framed pictures, personal belongings. Rustic Norwegian winter cabin; not modern, not bright.

## 6. Lived-in cabin
A family Christmas holiday suddenly interrupted. Dining table: used plates, cutlery, mugs, glasses, napkins, crumbs, unfinished food. Kitchen: dishes in the sink, packaging, utensils. Living room: books, newspapers, toys, blankets. Bedrooms: clothing, belongings, untidy bedding. Hallway: shoes, gloves, scarves, bags.
Window bench: two or three cushions. A wardrobe behind the kitchen door, clear of its swing. Bathroom shelves with folded towels, toilet paper, soaps, shampoo, perfumes, toiletries. A wicker laundry basket.
The upstairs room becomes the parents' bedroom: double bed with two pillows and natural bedding, two bedside tables with lamps, wardrobe, chest of drawers, curtains, rug, belongings, books, reading glasses, clothing, framed photographs and mementos that reveal no secret. Boxes go to storage; the gnome goes outside near the entrance, grounded, with a little snow.
A dormer nook on the upstairs landing: a real window over the lake, a cushioned seat, a matching exterior roof with snow.

## 7. Subtle abandonment
Overturned chair, cobwebs, dust, a few crooked frames, small groups of flies with natural movement and local spatial buzzing at dirty dishes and leftovers. Not a ruin: recent family life against physical neglect, on purpose.

## 8. Player view and atmosphere
Fine airborne dust, mostly visible in light; soft vignette; very subtle animated grain; natural depth; restrained stress-dependent distortion. No heavy blur, chromatic aberration, camera shake or found-footage look. Keep Claire's tiny personal light. Indoor lanterns switch like lights, with warm light and sounds.

## 9. Activity and audio
More frequent, clearer family and supernatural activity with real quiet periods; spatial cues invite investigation. Upstairs footsteps grow from light steps to stomping, with weight and wood resonance. Every autonomous door movement has synchronized spatial sound (hinges, strain, latches, impacts by intensity).

## 10. New supernatural events
- **The knock:** passing an eligible closed interior door, a sudden violently loud knock from the other side. Nothing behind it.
- **Passing death shadows:** occasionally seeping through floors, beds and furniture, rising or descending through the building; forest-death audio signature; harmless; varied places and frequency.
- **Garage first entry:** loud aggressive barking once Claire is fully inside; the instant it stops, the door behind her slams, with impact and hardware sound and no gap. No dog. The door reopens normally.
- **Upstairs window:** looking out of an upstairs window, a death shadow slowly rises beneath it, no sting; it vanishes and quiet, distinct whispers come from right behind her. Nothing there.
All keep player control, have eligibility rules and avoid repetition.

## 11. The snowman pursuit
Rare, under elevated stress. Otherwise an innocent, stationary snowman. It leans unnaturally towards Claire and glides at her with no walking. Fleeing: heavy rolling, compacting snow behind her while she looks away. Standing her ground or turning back: a terrible howl and it bursts into a violent cloud of snow that blasts into view and past her, with directional sound. Looking away and back at its place: it stands there, undisturbed. Frightening, not comic; no damage, camera control or loss of control.

## 12. Investigation journal
J (and a controller button) opens Claire's notebook: worn paper, legible handwriting, chronological entries with in-game times, small original pencil sketches, page-turn sounds, a subtle notice when an entry is added. Records what she actually experiences and investigates, gives natural hints, distinguishes unresolved from investigated, persists in the save, never duplicates. Claire's voice and present knowledge only; never reveals the truth. Reusable for more entries and drawings.

## 13. Chapter indicator
Small atmospheric indicator of the narrative chapter: understated serif, muted ivory, a gentle prominent fade-in at transitions then a small mark; optional in Settings; driven by the existing stages; spoiler-free names. Not a conventional HUD.

## 14. Cheat menu
Keep time, story and event controls. Add: unlock the hidden room (overriding its narrative lock, for inspection only, with no revelations, dialogue, chapter change or narrative events) and restore the lock; trigger passing shadows, the knock, garage barking and slam, the window apparition, the snowman pursuit, escalating footsteps; adjust or preview stress. Events can be tested independently without corrupting progress.

## 15. Quality and performance
Visual credibility, atmosphere, audio and smooth performance first; good assets over crude primitives. Room-by-room inspection: living room, kitchen, dining, hallway, bathroom, storage, parents' bedroom, Emily's room, landing and dormer, hidden room, garage and shed, exterior and forest. Test the whole forest return with repeated refusals and its ending. Verify every new event. Practical validation only.

## 16. Delivery
Update the GDD; document the events and the journal. Dedicated branch; existing releases kept. Playable Windows build, commit and push, release through the established release and GameDevTracker workflow. Report: features, fixed observations, new audio and visual assets, known issues, performance findings, download link. Ready for a meaningful visual and gameplay playtest.

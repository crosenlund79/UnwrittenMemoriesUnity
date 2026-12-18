# The Unwritten Life: story and roadmap

Design record for U002. Chapter One is built. Everything after it is a plan, not a commitment; the owner approves each chapter.

## The premise
Claire is a character in an unfinished novel. The author is not cruel, and is perhaps not even aware that she can suffer: they are simply writing, revising, cutting and starting again. To Claire, all of it is her life. Her memories are thin because nobody has written them yet. The rooms change because the author changes their mind. The doors in the Hall lead to drafts.

The game tells this in five stages. Answers come as early as questions do. By the end of Chapter One the player knows that somebody is writing Claire. What stays open is who that is, why they write, and what she can do about it.

| Stage | What the player understands | Where it happens |
|---|---|---|
| 1. Something is wrong | Her memories are thin and her rooms feel staged. The Hall is impossible. | Chapter One, start |
| 2. Contradictions | One birthday exists in two versions. A father is in one photograph and missing from the next. A man's name is crossed out twice. | Chapter One (Sunday, cabin) |
| 3. Someone is writing | Typed pages describe what she just did and said, with corrections. | Chapter One (Hall pages, manuscript) |
| 4. She is fictional | The typewriter types what she is about to do, and then does it. | End of Chapter One; Chapter Two |
| 5. She tries to change it | She tries to write back, refuse a sentence, or open a door that was never written. | Chapters Three and Four |

## Places
- **The cabin.** The sanctuary and her "real" home. She returns to it through the bathroom door in the Hall. She examines things here: the manuscript desk (the reader for every page she has found), photographs and the typewriter. It becomes less reliable chapter by chapter. In Chapter One the bedroom door locks once the contradictions start; the front door locks once she knows someone is writing ("There's nothing out there any more."); and a radio plays a waltz nobody switched on.
- **The Hall of Memories.** The author's drawer of drafts. A numbered door opens only once its draft has been written. The doors the chapter has not reached say so ("Not yet"), so a locked door means unwritten, not hidden. Pages turn up by the doors she has been through.
- **Memories (drafts).** The U001 horror experiments, plus Sunday, the first quiet one. Each is a scene in somebody's book: some finished, some abandoned, some rewritten while she stands in them.

## Chapter One: The First Draft (playable)
1. **Waking.** U000's intro: the bathroom mirror and "You look like a zombie". The bathroom door opens onto the Hall.
2. **Hall, first visit.** A typed page on the chair by the mirror describes the mirror scene word for word, with one sentence struck out and rewritten (*fragment: mirror*). The author's notes hang on a clipboard further in (*notes*), and a shadow answers them. Four doors are written: 4711, 4712, 4713 and 4715.
3. **Sunday, door 4712.** A whole, peaceful memory: her birthday, her family in the garden, the radio and the cake. Photographs, a card and the candles are all there to pick up (*photo_family, card*). Walk past the end of the garden and the lawn simply stops. Beyond it is white paper with half-written sentences drifting in it. Go further and the world whites out and sets her back on the lawn.
4. **The other doors.** The hospital room (4711), sleep paralysis (4713) and the forest (4715). Once she has been through a door, a page waits for her beside it: an alternative opening, "start again", "not decided" (*alt_opening, start_again, not_decided*). These are the author's discarded attempts at those scenes.
5. **Stage 2.** It begins once she has found the family photograph and four fragments. Back in Sunday it is *draft B*: no coat on the hook, three chairs, a second photograph with her father gone (*photo_family_b*), and a typed page about the candles (*candles*). Mum calls her Clara. The sign on door 4712 is blank. In the cabin the picture on the wall is now a photograph of a couple, with the man's name crossed out twice (*photo_couple*).
6. **Stage 3.** It begins once she has the candles page and two of the three door pages. The Hall tells her to go home. The front door of the cabin no longer opens.
7. **The typewriter.** As she nears the desk, it types by itself. The page describes her walking to the desk; then it describes what she will do tomorrow (*typed*). The chapter card follows: "End of Chapter One: The First Draft". Door 5224 opens, the next page waits beside it (*chapter_two*), and the burn ward recognises her: "It said I would come here."

There are twelve fragments; the manuscript header counts them. The stages unlock by what she has found, not by how long she has played.

## Chapter Two: Revisions (planned)
- The author's corrections reach the cabin. Furniture moves between visits, labels appear on objects, and a sentence is crossed out on the wall in her own hand.
- 5224 (burn ward): the page warned her she would come here. A covered figure who might be a deleted Claire.
- 6012 (drowning) and 4716 (balancing act) as drafts of one scene, a fall, written two ways.
- Pages begin to describe the future, and the cabin acts on them before she does.
- Faces: the photographs' faces blur further each time she looks.

## Chapter Three: The Abandoned (planned)
- The mannequin maze (5213) is a storeroom of discarded Claires, each dressed for a different version of her life.
- The sound maze (6017) and the carnival: other people's names for her (Clara, Claire, Clare).
- Whether the Shadows are drafts the author threw away stays open. They react to the typewriter.

## Chapter Four: The Margin (planned)
- Stage 5. She writes back. The typewriter accepts her keys, and pages she types change a room.
- Endings, not yet chosen. The book is finished and she is written into it. She is left unwritten and free in the white. Or the author stops writing and the Hall goes quiet.

## Mysteries kept open on purpose
- Who the author is. The notes and the typing suggest one person; the handwriting suggests another.
- Whether her father left, died or was never written. Draft A and draft B both read as true.
- The man in the photograph, named Daniel or Tom (both crossed out).
- What the Shadows are. Discarded drafts is one reading; the game never confirms it.
- Whether the hospital room is a draft or the place the author writes from.

## Systems (Chapter One)
- `Story` (`Assets/Scripts/Story/Story.cs`): the stage, the found fragments and one-shot flags, saved in `GameState`.
- `Chapter`: the fragment texts, which page appears at which door, and which door opens at which stage.
- `StoryDirector`: dresses the Hall, the cabin and the experiments for the current stage when a scene loads, in Story mode only. The showcase is untouched.
- `Fragment` (pick up and read), `ManuscriptDesk` (the reader), `TypewriterScene` (the chapter climax).
- `SundayMemory` and `StoryBuilder.Sunday` (scene E12_Sunday), with draft A and draft B in one scene.

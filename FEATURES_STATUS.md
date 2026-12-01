# Lumiere — Feature Status

> Branch: `xr-android` | Last updated: 2026-10-29
> One row per feature. Details live in `LUMIERE_PROJECT_DOCS.md`; dated history in `CHANGELOG.md`.

**Status legend:** ✅ Implemented · 🟡 In progress (built, still being tested or finished) · ⬜ Not started

---

## 1. Find Object game

| Feature | Description | Status |
|---|---|---|
| Find Object core flow | NPC tells a first-person story hinting at a hidden kitchen item; player pages through it, taps "Look Around", then taps items to guess. | ✅ |
| Session pool | Stories and their TTS audio are generated in the background (2 ready, cached to disk) so a game starts instantly. | ✅ |
| Character metadata | Age range, gender and creature type per character, fed into the AI prompt. | ✅ |
| Per-character voice | Voice picked from age/gender (6 classic OpenAI voices), pitch from creature type. | ✅ |
| First-person prompts | Story and all follow-ups speak as the character ("I was thinking of…"). | ✅ |
| Difficulty levels | Easy/Medium/Hard: wrong taps before hint, story length, vocabulary. Picked on a pre-game panel. | ✅ |
| Difficulty applies to the current session | The pooled session about to start was generated before the choice, so the choice only affects the next one. Deferred by request. | ⬜ |
| Hint and reveal flow | After enough wrong taps a hint button glows the target item; a second miss shows the item in the HUD. | ✅ |
| Glow on all models | Glow covers every material on every renderer (fixed Watermelon_Fridge, Meat_Sandwich_Fridge). | ✅ |
| Stitched filler speech | Wrong-guess/hint reactions built from 4 short pre-recorded phrases per voice (156 clips), then a thinking indicator. | ✅ |
| No double filler | Replies no longer open with a second reaction after the recorded filler. Needs device check. | 🟡 |
| Fast follow-up model | Wrong-guess/hint/success replies use `gpt-4o-mini`; other benchmarked models listed in code to swap. | ✅ |
| Story keywords | Keywords from the story prompt shown as rounded chips under a "Keywords" label once guessing starts. | ✅ |
| Face picture-in-picture | Character face shown beside the bubble during guessing. | ✅ |
| Dialogue stack layout | HUD cards and bubble stack together without overlapping. | ✅ |
| Tap guard | New item taps are ignored until the current dialogue finishes. Needs device check. | 🟡 |
| Helper panel hides on success | Filler/hint panel is removed after the correct pick. Needs device check. | 🟡 |
| Continuous play | After a correct guess: "Find another" starts a new round in place, "I'm done" returns home. Needs device check. | 🟡 |

## 2. Settings and accessibility

| Feature | Description | Status |
|---|---|---|
| Accessibility settings | Font size, text color and panel background, saved between launches, opened from the gear button. | ✅ |
| Demo/config panel | Difficulty picker with a live readout of what each level changes. | ✅ |

## 3. Word Naming

Runs in the Focus Scene (our shared term for the pure-3D scene Find Object uses) with no return to the Main Scene between rounds. It follows the Find Object flow: a random character is framed in the same close-up and starts talking about the word, then the player answers.

| Feature | Description | Status |
|---|---|---|
| Word Naming shell | The Name button opens the Focus Scene and starts `WordNamingTask` (replaces the old Word_Exercise); rounds loop in place. | 🟡 |
| Random persona, Find camera | A random character is picked and framed with the same camera position and NPC staging as Find Object. | 🟡 |
| Character talks first | The character tells a short story with clues about the word (object not shown yet), paged with the ◀ ▶ arrows, as in Find Object. | 🟡 |
| "Show me" step | On the last line a "Show me" button reveals the object in the HUD, shows the keywords, and opens the answer step. | 🟡 |
| Version 1: choice boxes, audio only | Large rounded boxes (target plus 3 related items, same category first) inside a bubble-style panel. One tap selects and speaks the word, then Submit. The word is never shown. | 🟡 |
| Version 2: choice boxes, audio + text | Same, but tapping a box also reveals its word. | 🟡 |
| Version 3: letter tiles | The word's letters are scattered as tiles; tapping them places them in order so the word builds up; tap a placed letter to take it back; Submit checks it. Only words of 3 to 9 letters. | 🟡 |
| Version rotation | Rounds cycle through versions 1, 2, 3. | 🟡 |
| Wrong answer | The wrong box is greyed out (letters return to the pool) and the character gives one new clue (fast model). | 🟡 |
| After a correct answer | Success line, then "Next word" / "I'm done". | 🟡 |
| Round order / question types | How rounds are sequenced beyond the version rotation (name, category, color, use, place, related items) is deferred. | ⬜ |
| Related items shown in the HUD | Showing similar/related objects in the HUD cards as part of a question. | ⬜ |
| Category question | "What kind of thing is this?" with category answers. | ⬜ |
| Difficulty for naming | Common vs rare words, fewer or more choices, shorter or longer clues. | ⬜ |
| Voice input | Speaking the answer instead of tapping (no speech recognition in the project yet). | ⬜ |

### Other game ideas (not committed)

| Idea | Description | Status |
|---|---|---|
| Category naming | "Name three things you can eat" from objects in the scene. | ⬜ |
| Odd one out | Show several objects; player picks the one that doesn't belong and names why. | ⬜ |
| Use matching | Given a use ("you cut bread with it"), the player finds or names the object. | ⬜ |
| Color and attribute naming | Name the object by its color, shape or size. | ⬜ |
| Sentence completion | The character starts a sentence and the player supplies the missing word. | ⬜ |
| Repeat after me | Character says a word, the player repeats it; useful as a warm-up. | ⬜ |
| Word-to-picture match | Hear a word, tap the matching object. | ⬜ |
| Where does it go | Name the room or place an object belongs. | ⬜ |

## 4. Maintenance and cleanup

| Item | Description | Status |
|---|---|---|
| Project docs refreshed | `LUMIERE_PROJECT_DOCS.md` updated for continuous play and guessing-phase polish. | ✅ |
| `_hintLevel` unused | Assigned but never read; can be removed. | ⬜ |
| Hard-coded next-round delay | 0.5s wait before the next round is tied to the fade duration by hand. | ⬜ |

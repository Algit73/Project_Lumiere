# The Content Model

> Produced in phase 0 (step 0C.1). Used from phase 1 on by the `Lumiere.Content` module and the content validator.
> Related: the domain model in `ARCHITECTURE.md` §3, ages and levels in `EXPERIENCE.md` §1, decision record `adr/0004-persistence.md`.

## 1. What a content model is

Lumiere is made of two different things:

- **Code**: the engines that know *how* to run a naming game, a reading session or a role-play.
- **Content**: *what* those engines work with — the kettle in the kitchen, the word "kettle" and how it is pronounced, the clue "you boil water in it", the bank employee and what she says.

A **content model** is the agreed description of every kind of content: which pieces exist (a place, an object, a word, a conversation…), what each one must contain, and how they point to each other. Think of it as a set of forms. A word is always filled in the same form (spelling, sounds, syllables, which syllable is stressed, its first sound, its category, a simple meaning per level…), so every part of Lumiere can rely on finding the same things in the same places.

## 2. Why Lumiere needs one

| Reason | What it means in practice |
|---|---|
| **New places without new code** | City, shops, school, farm, transport are added as content packs. The engines read the same forms for every place (`ARCHITECTURE.md` §10) |
| **Every feature finds what it needs** | The cue ladder needs a word's use, category and first sound; the pronunciation coach needs its sounds and stress; reading needs key words. If the form guarantees them, no feature breaks on missing data |
| **Mistakes are caught before anyone sees them** | A validator checks every pack: a clue that is missing, a conversation step that leads nowhere, a word without its sounds. It runs in the editor and in the test gate |
| **AI can help write content safely** | Later (phase 6) the AI drafts new objects, words and texts; they must fit the forms and pass the validator before the author approves them |
| **Age and level are always known** | Every piece carries who it suits (age) and how hard it is (level), separately, so adults never get childish content |
| **Progress is measured the same way everywhere** | Every activity writes the same **evidence record**, so progress, the word schedule and reports work for games, reading, role-play and chat alike |

## 3. How it works

```mermaid
flowchart LR
  subgraph AUTHOR[1 · Written]
    A1[Author or planner<br/>in the Unity editor]
    A2[AI draft<br/>reviewed by the author — later]
  end
  subgraph PACK[2 · Stored as a content pack]
    P[One scenario<br/>places · objects · words<br/>activities · texts · conversations]
  end
  subgraph CHECK[3 · Checked]
    V[Validator<br/>the forms + the rules]
  end
  subgraph USE[4 · Used by the engines]
    E1[Activity engine<br/>naming, find, sort…]
    E2[Reading engine]
    E3[Dialogue engine<br/>role-play]
    E4[Lumiere<br/>cues, chat, objects to show]
  end
  subgraph BACK[5 · Results]
    R[Evidence records<br/>one per answer]
    L[Learner model<br/>progress, word schedule]
  end
  A1 & A2 --> P --> V
  V -- passes --> E1 & E2 & E3 & E4
  V -- fails --> A1
  E1 & E2 & E3 & E4 --> R --> L
```

1. **Written.** Content is made in the Unity editor (one asset per piece), and later drafted by the AI and reviewed.
2. **Stored as a content pack.** All content of one scenario (for example Home) belongs to one pack.
3. **Checked.** The validator checks the forms (are all fields there, with the right kind of value?) and the rules between them (does every reference point to something that exists?). A pack that fails cannot be used.
4. **Used.** The engines load the pack and work from it; they never contain content themselves.
5. **Results.** Every answer produces an evidence record; the learner model turns those into progress.

## 4. The pieces and how they connect

```mermaid
flowchart TB
  SC[Scenario<br/>Home] --> PL[Place<br/>Kitchen]
  PL --> EN1[Entity: item<br/>Kettle]
  PL --> EN2[Entity: character<br/>Charles]
  EN1 -- named by --> W1[Word<br/>kettle]
  EN1 -- parts --> W2[Words<br/>lid · handle · switch]
  AC[Activity<br/>Name kitchen things] -- uses --> PL
  TX[Text<br/>A shopping note] -- key words --> W3[Words<br/>milk · bread]
  DG[Conversation<br/>Take out cash] -- happens at --> PL2[Place<br/>Bank counter]
  DG -- other side played by --> EN3[Character<br/>Maya]
  AC -. answers produce .-> EV[Evidence record]
```

| Piece | What it is | Most important fields |
|---|---|---|
| **Scenario** | A real-life setting | Its places; which views it supports (3D, first person, AR…) |
| **Place** | One space inside a scenario | Its scene, its size at life size and on a table, the objects in it |
| **Entity** | Anything in a place: an **item** (kettle), a **character** (Charles), a **landmark** (the bank on the map) | The word that names it; a short description; its **use** (the first clue); what you can do with it (open, pick up…); its **parts**, each with a word |
| **Character** (part of an entity) | Who a character is | Age range, gender, creature, short biography, personality, the **roles** it can play (bank employee, customer…) |
| **Word** (lexicon entry) | A word or phrase | Spelling; **sounds** (one per item, IPA); syllables; **which syllable is stressed**; **first sound**; category; colour and other attributes; how common it is; a **simple meaning per level**; picture; 3D model |
| **Activity** | A kind of practice | Its type (naming, find, sort, reading, role-play…); the **skill** it trains; producing or understanding mode; levels; number of rounds; answer types; where its rounds come from; the cue ladder |
| **Text** | Something to read | Kind (sign, note, story, magazine, news); **source** (our own, AI-written and reviewed, or licensed); topics; whether it is sensitive (hidden by default); sentences with key words; questions |
| **Conversation** (dialogue script) | A role-play | The place; who plays whom (and whether roles can switch); the **goal and its slots** (for example amount = 50 pounds); the help that fades (sentences → key words → free); the steps; what counts as success |
| **Evidence record** (runtime, not authored) | One answer | Who, when, which activity, skill, level and word; the outcome; **which cue step was needed**; who helped; how long it took; **tap, text, voice or picture**; pronunciation result; whether the word was practised before |

**On every piece:** `tags.age` (which age groups it suits) and `tags.level` (1–6). They are separate on purpose.

## 5. A worked example: the kettle

The kitchen pack says: the **Kitchen** place contains the **Kettle**. The kettle is named by the word **"kettle"**, its use is *"You boil water in it."*, and it has three parts — lid, handle, switch — each with its own word.

The word "kettle" says: sounds *k ɛ t əl*, syllables *ket·tle*, stress on the first, first sound */k/*, category *kitchen appliance*, colour blue, very concrete, meaning at level 1 *"You boil water in it."*

That is everything Lumiere needs to:

| Feature | Uses |
|---|---|
| Naming round | The kettle in the scene, the word, three other kitchen words as choices |
| Cue ladder | Step 1 *use* → step 2 *category and place* → step 3 *first sound /k/* → step 4 *first syllable "ket"* → step 5 *whole word* |
| Say it | Sounds and stress for the word check and the pitch curve |
| Inspect up close | The parts and their words (lid, handle, switch) |
| Lumiere's chat | The 3D model to show, and the simple meaning |
| Progress | One evidence record per answer, tied to the word "kettle" |

## 6. The files in this folder

| File | What it is |
|---|---|
| `content-pack.schema.json` | The forms for a content pack, written as a JSON Schema (a standard, machine-checkable way to describe a form) |
| `evidence.schema.json` | The form for an evidence record |
| `examples/home-kitchen.pack.json` | A filled-in example: the Home kitchen |
| `examples/bank-counter.pack.json` | A filled-in example: the bank counter and the "take out cash" role-play |
| `examples/evidence.example.json` | A filled-in evidence record |
| `validate.py` | The reference validator. The Unity validator in phase 1 (step 1.6) must apply exactly the same rules |

Run it with `python validate.py` (needs `pip install jsonschema`).

## 7. The rules the validator adds to the forms

The forms check each piece on its own. These rules check how the pieces fit together:

1. Every id is unique in the pack.
2. Every reference points to something of the right kind that exists (a place's objects, an object's word and parts, an activity's places and texts, a conversation's place and character).
3. Every **item** has a *use* — otherwise the first clue of the cue ladder would be missing.
4. A word's stressed syllable is one of its syllables; its related words exist.
5. An activity's level is one of the levels it offers.
6. Texts at level 4 or below have sentences of at most 12 words; licensed texts name their licence; key words without a word entry are reported as warnings.
7. Conversations: every step leads to a step that exists; every line of the other side has words (or an AI prompt); every goal slot is filled by some step of the user; the final step exists.

## 8. How we know it works (check RC-0-06)

| Check | Result (2026-12-17) |
|---|---|
| Home kitchen example | Passes: no errors, no warnings |
| Bank counter example | Passes: no errors, no warnings |
| Evidence example | Passes |
| Seven copies broken on purpose (a missing word, a conversation step leading nowhere, a slot never filled, stress outside the syllables, an item without a use, level 9, a character without its data) | **All seven caught** |

## 9. How to add new content (from phase 1)

1. Create the pieces in the Unity editor (or accept an AI draft in phase 6).
2. Give each piece its age and level tags.
3. Run the validator (in the editor, or through the test gate) and fix what it reports.
4. The engines pick the new content up; no code changes.

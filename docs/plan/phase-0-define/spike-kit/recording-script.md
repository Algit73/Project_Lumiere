# Recording script — for the author

> Part of the spike kit (`plan/phase-0-define/spike-kit/README.md`). You record once; the recordings become a fixed test set that is used every time a speech model is tried or changed.

## Why we record

The speech spikes must answer: *does Lumiere understand spoken answers well and fast enough on the Pixel 10?* and *can it notice when one sound in a word is said differently?* To measure that we need real speech whose correct answer we already know. A computer voice would make the recogniser look better than it is, so it cannot be used. Your recordings are that real speech.

Because the same recordings are used every time, results stay comparable: if a new model scores 94% and the old one 91%, the difference comes from the model, not from a different day or voice.

## Where it happens and where the files go

- **On the Pixel 10**, in a small recording screen the implementer builds first (*Spike Recorder*). It shows one item at a time: tap **Record**, say it, tap **Stop**, hear it back, then **Keep** or **Redo**.
- The files are copied to your PC (`SpikeData/recordings/` in the project folder). That folder is **git-ignored**: the recordings never go to GitHub.
- They leave your PC only during the online recognition test, when they are sent to OpenAI to be transcribed (the same as using any OpenAI voice feature).

## Before you start

- A normal room, normal background (no music or TV). It does not have to be silent: real use will not be.
- Hold the phone as you would when using the app, about 30 cm from your mouth.
- Speak in your normal voice and speed. Do not over-pronounce. If something comes out wrong, press **Redo**.
- Take a break between the two sessions, or do them on different days.

## Session A — words (about 15 minutes, 160 recordings)

| Part | What you say | Count |
|---|---|---|
| A1 | The 50 household words in `words.csv`, one at a time (kettle, toaster, cup…) | 50 |
| A2 | The same 50 again (the app shuffles the order) | 50 |
| A3 | The same 50 a third time (shuffled again) | 50 |
| A4 | **Hesitant answers**: the first 10 words said the way someone searching for a word might, for example *"the… the… kettle"* or *"erm… cup"* | 10 |

Used for: recognition accuracy and speed (AT-0-01) and pitch curves (AT-0-04). Part A4 is extra: it shows whether a hesitant answer is still understood (recorded, no pass mark).

## Session B — sentences, vowels and changed sounds (about 12 minutes, 75 recordings)

| Part | What you say | Count |
|---|---|---|
| B1 | The 20 short sentences in `sentences.csv` (*"Can I have a cup of tea, please?"*) | 20 |
| B2 | Long vowels, each held for about 2 seconds: **"eee"** (as in *see*), **"ahh"** (as in *father*), **"ooo"** (as in *food*) — 5 times each | 15 |
| B3 | 20 words from `sound-changes.csv`, each said **twice**: first correctly (*kettle*), then with the one sound changed as shown on screen (*"gettle"*) | 40 |

Used for: dictation accuracy (AT-0-02), vowel measurement (AT-0-05) and spotting a changed sound (AT-0-06).

## After recording

The implementer copies the files from the phone, checks the list is complete (235 files plus a list of them), and starts measuring. You will see the results in the spike reports, with the raw numbers.

"""
generate_filler_phrase_audio.py

Offline helper (NOT part of the Unity runtime) that synthesizes the stitched filler-phrase audio
clips used by FillerPhraseBankSO via the OpenAI Text-to-Speech API — ONE clip per phrase PER VOICE,
so every character's filler speech matches their own TTS voice (see CharacterVoiceMap.cs) instead
of a single fixed narrator voice like the older generate_filler_audio.py/FillerLineBankSO.

Workflow:
    1. In Unity: Tools > Lumiere > Create Filler Phrase Bank Asset   (first time only)
    2. In Unity: Tools > Lumiere > Export Filler Phrases To JSON
       (writes Assets/Scripts/OpenAI/Tools/filler_phrases.json)
    3. Run this script from anywhere:  python generate_filler_phrase_audio.py
       (reads the same OPENAI_KEY.txt already used by OpenAIBasics.cs)
    4. Back in Unity: Tools > Lumiere > Auto-Assign Filler Phrase Clips

Output:
    Assets/Audio/FillerPhrases/wrong_part1_00_alloy.mp3, wrong_part1_00_ash.mp3, ...
    (one file per phrase x per voice — <context>_<part>_<index>_<voiceId>.mp3)

This generates phrases x voices clips (e.g. ~20 phrases x 11 voices = ~220 short clips) — each is
a couple words, so individual requests are cheap, but there are a lot of them; the script just
runs them one at a time and prints progress.

Requires: pip install requests
"""

import json
import os
import sys

import requests

SCRIPT_DIR = os.path.dirname(os.path.abspath(__file__))
# Assets/Scripts/OpenAI/Tools/ -> Assets/
ASSETS_DIR = os.path.abspath(os.path.join(SCRIPT_DIR, "..", "..", ".."))

KEY_PATH = os.path.join(ASSETS_DIR, "Scripts", "OpenAI", "OPENAI_KEY.txt")
JSON_PATH = os.path.join(SCRIPT_DIR, "filler_phrases.json")

OUT_DIR = os.path.join(ASSETS_DIR, "Audio", "FillerPhrases")

TTS_MODEL = "tts-1"
TTS_URL = "https://api.openai.com/v1/audio/speech"


def load_api_key() -> str:
    with open(KEY_PATH, "r", encoding="utf-8") as f:
        return f.read().strip()


def load_phrases() -> dict:
    if not os.path.exists(JSON_PATH):
        sys.exit(
            f"Missing {JSON_PATH}.\n"
            "Run Tools > Lumiere > Export Filler Phrases To JSON in Unity first."
        )
    with open(JSON_PATH, "r", encoding="utf-8") as f:
        return json.load(f)


def synthesize(api_key: str, text: str, voice: str, out_path: str) -> None:
    response = requests.post(
        TTS_URL,
        headers={
            "Authorization": f"Bearer {api_key}",
            "Content-Type": "application/json",
        },
        json={
            "model": TTS_MODEL,
            "voice": voice,
            "input": text,
            "response_format": "mp3",
        },
        timeout=60,
    )
    response.raise_for_status()
    with open(out_path, "wb") as f:
        f.write(response.content)


def generate_context(api_key: str, context_name: str, parts: dict, voices: list) -> None:
    os.makedirs(OUT_DIR, exist_ok=True)
    for part_name, texts in parts.items():
        for i, text in enumerate(texts):
            for voice in voices:
                filename = f"{context_name}_{part_name}_{i:02d}_{voice}.mp3"
                out_path = os.path.join(OUT_DIR, filename)
                print(f"  [{filename}] \"{text}\" ({voice})")
                synthesize(api_key, text, voice, out_path)


def main() -> None:
    api_key = load_api_key()
    data = load_phrases()
    voices = data.get("voices", [])

    print(f"Generating {len(voices)} voice(s) for wrong-guess phrases...")
    generate_context(api_key, "wrong", data.get("wrong", {}), voices)

    print(f"Generating {len(voices)} voice(s) for hint phrases...")
    generate_context(api_key, "hint", data.get("hint", {}), voices)

    print("\nDone. In Unity: Tools > Lumiere > Auto-Assign Filler Phrase Clips")


if __name__ == "__main__":
    main()

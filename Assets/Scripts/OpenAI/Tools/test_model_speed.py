"""
test_model_speed.py

Ad hoc benchmark (NOT part of the Unity runtime) comparing chat-completion latency across
candidate models for Find Object's follow-up turns (wrong-guess/hint/success — see
FindObjectTask.RunFollowupAsync / OpenAIBasics.FAST_MODEL). Not referenced by any Editor tool.

Run: python test_model_speed.py
"""

import json
import os
import statistics
import time

import requests

SCRIPT_DIR = os.path.dirname(os.path.abspath(__file__))
ASSETS_DIR = os.path.abspath(os.path.join(SCRIPT_DIR, "..", "..", ".."))
KEY_PATH = os.path.join(ASSETS_DIR, "Scripts", "OpenAI", "OPENAI_KEY.txt")
CHAT_URL = "https://api.openai.com/v1/chat/completions"

# Candidates: the current main-story model, the current fast-follow-up model, and whatever else
# is worth comparing. "sol-luna" is included as given — if it's not a real/available model id,
# the API will just return an error, which this script reports instead of guessing.
MODELS = ["gpt-5-mini", "gpt-5-nano", "gpt-5.6-luna", "gpt-4o-mini", "gpt-4.1-nano", "gpt-3.5-turbo"]
TRIALS = 3

# Representative of a real follow-up turn (RunFollowupAsync sends the growing conversation, but
# the actual new turn being responded to is short like this one).
MESSAGES = [
    {"role": "system", "content": "You are Lumiere, a friendly character in a kitchen-finding "
                                   "game for a player with aphasia. Stay warm, encouraging, brief."},
    {"role": "user", "content": "The player just tapped \"Knife\" located at Kitchen Table, row 2, "
                                 "which is NOT the item we are looking for. Stay in first person, "
                                 "gently let the player know that is not it, give a soft spatial "
                                 "nudge without stating the target's name. Keep it to 1-3 short "
                                 "lines. Respond ONLY with this JSON: "
                                 "{\"lines\":[\"<line 1>\",\"...\"]}"},
]


def load_api_key() -> str:
    with open(KEY_PATH, "r", encoding="utf-8") as f:
        return f.read().strip()


def call_once(api_key: str, model: str):
    """Always returns (elapsed_seconds, content_or_None, error_or_None)."""
    start = time.perf_counter()
    response = requests.post(
        CHAT_URL,
        headers={
            "Authorization": f"Bearer {api_key}",
            "Content-Type": "application/json",
        },
        json={"model": model, "messages": MESSAGES},
        timeout=60,
    )
    elapsed = time.perf_counter() - start

    if response.status_code != 200:
        return elapsed, None, f"{response.status_code} {response.text[:200]}"

    data = response.json()
    content = data["choices"][0]["message"]["content"]
    return elapsed, content, None


def main() -> None:
    api_key = load_api_key()
    results = {}

    for model in MODELS:
        print(f"\n=== {model} ===")
        times = []
        last_error = None
        for i in range(TRIALS):
            elapsed, content, error = call_once(api_key, model)
            if error is None:
                print(f"  trial {i+1}: {elapsed:.2f}s")
                times.append(elapsed)
            else:
                last_error = error
                print(f"  trial {i+1}: FAILED after {elapsed:.2f}s — {error}")

        if times:
            results[model] = {
                "avg": statistics.mean(times),
                "min": min(times),
                "max": max(times),
                "trials": len(times),
            }
        else:
            results[model] = {"error": last_error}

    print("\n=== Summary ===")
    for model, stats in results.items():
        if "error" in stats:
            print(f"  {model}: FAILED — {stats['error']}")
        else:
            print(f"  {model}: avg {stats['avg']:.2f}s  (min {stats['min']:.2f}s, max {stats['max']:.2f}s, "
                  f"{stats['trials']}/{TRIALS} succeeded)")

    successful = {m: s for m, s in results.items() if "error" not in s}
    if successful:
        fastest = min(successful, key=lambda m: successful[m]["avg"])
        print(f"\nFastest: {fastest} ({successful[fastest]['avg']:.2f}s avg)")


if __name__ == "__main__":
    main()

"""Reference content validator (step 0C.1, check RC-0-06).

Checks every example against its JSON Schema, then the rules a schema cannot express:
references between ids, lexicon coverage, level and age consistency, dialogue flow.
The Unity validator in phase 1 (step 1.6) must apply the same rules; this script is its specification.

Usage:  python validate.py            (validates examples/*.pack.json and examples/evidence.example.json)
Needs:  pip install jsonschema
"""
import glob, json, os, sys
from jsonschema import Draft202012Validator

HERE = os.path.dirname(os.path.abspath(__file__))
load = lambda p: json.load(open(p, encoding="utf-8"))

def rule_errors(pack):
    errs = []
    ids = {}
    def add(kind, items):
        for it in items or []:
            if it["id"] in ids: errs.append(f"duplicate id {it['id']}")
            ids[it["id"]] = kind
    add("place", pack.get("places")); add("entity", pack.get("entities")); add("lexicon", pack.get("lexicon"))
    add("activity", pack.get("activities")); add("text", pack.get("texts")); add("dialogue", pack.get("dialogues"))
    def need(ref, kind, where):
        if ids.get(ref) != kind: errs.append(f"{where}: '{ref}' is not a {kind} in this pack")
    sc = pack["scenario"]
    for p in sc["places"]: need(p, "place", f"scenario {sc['id']}")
    for pl in pack.get("places", []):
        for e in pl["entities"]: need(e, "entity", f"place {pl['id']}")
    for en in pack.get("entities", []):
        need(en["lexicon"], "lexicon", f"entity {en['id']}"); need(en["place"], "place", f"entity {en['id']}")
        for part in en.get("parts", []): need(part["lexicon"], "lexicon", f"entity {en['id']} part {part['name']}")
        if en["kind"] == "item" and "use" not in en: errs.append(f"entity {en['id']}: items need 'use' (cue step 1)")
    for lx in pack.get("lexicon", []):
        if lx["stress"] >= len(lx["syllables"]): errs.append(f"lexicon {lx['id']}: stress index outside its syllables")
        for r in lx.get("related", []):
            if r not in ids: errs.append(f"lexicon {lx['id']}: related '{r}' missing")
    for ac in pack.get("activities", []):
        it = ac["items"]
        for p in it.get("places", []): need(p, "place", f"activity {ac['id']}")
        for e in it.get("entities", []): need(e, "entity", f"activity {ac['id']}")
        for t in it.get("texts", []): need(t, "text", f"activity {ac['id']}")
        for d in it.get("dialogues", []): need(d, "dialogue", f"activity {ac['id']}")
        if ac["tags"]["level"] not in ac["levels"]: errs.append(f"activity {ac['id']}: its tag level is not among its levels")
    for tx in pack.get("texts", []):
        for s in tx["sentences"]:
            if len(s["text"].split()) > 12 and tx["tags"]["level"] <= 4: errs.append(f"text {tx['id']}: sentence longer than 12 words for level {tx['tags']['level']}")
            for w in s.get("words", []):
                if w not in ids: errs.append(f"text {tx['id']}: key word '{w}' has no lexicon entry yet (warning)")
        if tx["source"] == "licensed" and not tx.get("licence"): errs.append(f"text {tx['id']}: licensed text needs a licence")
    for dg in pack.get("dialogues", []):
        need(dg["place"], "place", f"dialogue {dg['id']}")
        if "characterEntity" in dg["roles"]: need(dg["roles"]["characterEntity"], "entity", f"dialogue {dg['id']}")
        steps = {s["id"]: s for s in dg["steps"]}
        slots = {s["name"] for s in dg["goal"]["slots"]}
        filled = set()
        for s in dg["steps"]:
            if "next" in s and s["next"] not in steps: errs.append(f"dialogue {dg['id']}: step {s['id']} goes to missing '{s['next']}'")
            if s["speaker"] == "character" and not (s.get("line") or s.get("aiPrompt")): errs.append(f"dialogue {dg['id']}: step {s['id']} has no line")
            filled |= set(s.get("fills", []))
        if dg.get("success", {}).get("allSlots") and slots - filled: errs.append(f"dialogue {dg['id']}: slots never filled {sorted(slots - filled)}")
        end = dg.get("success", {}).get("endStep")
        if end and end not in steps: errs.append(f"dialogue {dg['id']}: end step '{end}' missing")
    return errs

def main():
    ok = True
    pack_schema = Draft202012Validator(load(os.path.join(HERE, "content-pack.schema.json")))
    ev_schema = Draft202012Validator(load(os.path.join(HERE, "evidence.schema.json")))
    for f in sorted(glob.glob(os.path.join(HERE, "examples", "*.pack.json"))):
        pack = load(f)
        schema_errs = [f"{'/'.join(map(str, e.path))}: {e.message}" for e in pack_schema.iter_errors(pack)]
        rules = rule_errors(pack) if not schema_errs else []
        warns = [r for r in rules if r.endswith("(warning)")]; real = [r for r in rules if not r.endswith("(warning)")]
        status = "PASS" if not schema_errs and not real else "FAIL"
        ok &= status == "PASS"
        print(f"{status}  {os.path.basename(f)}  ({len(schema_errs)} schema errors, {len(real)} rule errors, {len(warns)} warnings)")
        for e in schema_errs + real + warns: print("   -", e)
    f = os.path.join(HERE, "examples", "evidence.example.json")
    errs = [e.message for e in ev_schema.iter_errors(load(f))]
    ok &= not errs
    print(f"{'PASS' if not errs else 'FAIL'}  evidence.example.json  ({len(errs)} schema errors)")
    for e in errs: print("   -", e)
    sys.exit(0 if ok else 1)

if __name__ == "__main__":
    main()

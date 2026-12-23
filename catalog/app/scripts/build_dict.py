"""Builds catalog/app/dict/<letter>.json from thichhoc-dict (CC BY-SA 4.0) plus glossary.tsv.
Run once, and again after editing glossary.tsv:  python build_dict.py <thichhoc-dict folder>"""
import collections, json, sys
from pathlib import Path

APP = Path(__file__).resolve().parent.parent


def key(word):
    return word[0] if "a" <= word[0] <= "z" else "_"


def plural(term):
    if term.endswith("s"):
        return []
    if term.endswith("y") and term[-2] not in "aeiou":
        return [term[:-1] + "ies"]
    return [term + ("es" if term.endswith(("x", "ch", "sh")) else "s")]


def main(src):
    entries = []
    for f in sorted(Path(src, "dict-en-vi", "data", "entries").glob("*.jsonl")):
        entries += [json.loads(line) for line in f.read_text(encoding="utf-8").splitlines() if line.strip()]
    if not entries:
        sys.exit("No entries found: check the thichhoc-dict folder")
    entries.sort(key=lambda e: -e.get("freq", 0))
    words = collections.defaultdict(list)   # word -> [[pos, ipa, [vi], [en]]]
    forms = collections.defaultdict(list)   # inflected form -> [base words]

    def point(form, base):
        if form != base and base not in forms[form]:
            forms[form].append(base)

    for line in (APP / "scripts" / "glossary.tsv").read_text(encoding="utf-8").splitlines():
        if not line.strip() or line.startswith("#"):
            continue
        term, vi, en, *pos = line.split("\t")
        words[term].append([pos[0] if pos else "ML", "", [vi], [en] if en else []])
        if not pos:
            for p in plural(term):
                point(p, term)
    for e in entries:
        w, vi = e["headword"].lower(), e["senses_vi"]
        words[w].append([e["pos"], e.get("pron", ""), vi, (e.get("senses_en") or e.get("gloss_en", []))[:len(vi)]])
        for i in e.get("inflections", []):
            point(i.lower(), w)

    out = APP / "dict"
    out.mkdir(exist_ok=True)
    shards = collections.defaultdict(lambda: {"w": {}, "f": {}})
    for w, v in words.items():
        shards[key(w)]["w"][w] = v
    for f, v in forms.items():
        shards[key(f)]["f"][f] = v
    for k, v in shards.items():
        (out / f"{k}.json").write_text(json.dumps(v, ensure_ascii=False, separators=(",", ":"), sort_keys=True),
                                       encoding="utf-8", newline="\n")
    print(f"{len(words)} words, {len(forms)} forms, {len(shards)} files")


if __name__ == "__main__":
    main(sys.argv[1])

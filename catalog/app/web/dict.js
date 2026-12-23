// Offline English-Vietnamese lookup over ../dict/<letter>.json (built by scripts/build_dict.py).
export const clean = s => String(s).normalize("NFKC")   // PDF ligatures such as "ﬁ"
  .replace(/\u00ad/g, "").replace(/[’‘]/g, "'").toLowerCase()
  .replace(/-[ \t]*\r?\n\s*/g, "-").replace(/\s+/g, " ")
  .replace(/^[^\p{L}\p{N}]+|[^\p{L}\p{N}]+$/gu, "").replace(/'s$/, "");

const own = (o, k) => Object.hasOwn(o, k) ? o[k] : null;  // "constructor" is a word, not a property

// load(letter) resolves to {w: {word: entries}, f: {form: [bases]}}
export async function lookup(text, load) {
  const shard = w => load(/^[a-z]/.test(w) ? w[0] : "_");
  // the word itself, then the base words it is a form of
  const one = async w => {
    const d = await shard(w), out = [];
    if (own(d.w, w)) out.push({ word: w, entries: d.w[w] });
    for (const base of own(d.f, w) || []) {
      const e = own((await shard(base)).w, base);
      if (e) out.push({ word: base, entries: e });
    }
    return out;
  };
  const q = clean(text);
  if (!q) return [];
  // "embed-\nding" across a line break is one word; "state-of-the-art" keeps its hyphens
  const tries = q.includes("-") ? [q, q.replace(/-/g, ""), q.replace(/-/g, " ")] : [q];
  for (const t of tries) {
    const hit = await one(t);
    if (hit.length) return hit;
  }
  const words = q.split(/[ -]/).map(clean).filter(Boolean);
  if (words.length < 2) return [];
  return (await Promise.all(words.slice(0, 6).map(one))).flat();
}

// short text saved into a note
export const summary = hits => hits.map(h => h.entries.slice(0, 3)
  .map(([pos, ipa, vi]) => `${h.word} (${pos})${ipa ? " " + ipa : ""}: ${vi.join("; ")}`).join("\n")).join("\n");

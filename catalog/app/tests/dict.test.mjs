// node tests/dict.test.mjs   (run after build_dict.py)
import assert from "node:assert";
import { readFileSync } from "node:fs";
import { lookup, summary } from "../web/dict.js";

const load = async k => JSON.parse(readFileSync(new URL(`../dict/${k}.json`, import.meta.url), "utf8"));
const words = async t => (await lookup(t, load)).map(h => h.word);

assert((await words("run")).includes("run"));
assert((await words("ran")).includes("run"));
assert((await words("Matrices,")).includes("matrix"));
assert((await words("gradient")).includes("gradient"));
for (const w of ["overfitting", "backpropagation", "embeddings", "hyperparameter", "datasets", "gradient descent"])
  assert((await lookup(w, load)).length, w);
assert((await words("embed-\nding")).includes("embedding"));
assert((await words("classiﬁer")).includes("classifier"));
assert((await words("the model's")).includes("model"));
for (const w of ["the", "of", "although", "whereas"]) assert((await words(w)).includes(w), w);
assert.deepStrictEqual(await words("zzzqqq"), []);
assert.deepStrictEqual(await words("  ... "), []);
assert((await words("constructor")).includes("constructor"));
assert(summary(await lookup("overfitting", load)).includes("quá khớp"));
console.log("dict ok");

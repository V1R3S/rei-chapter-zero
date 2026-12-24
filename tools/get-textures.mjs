// Downloads the original textures of the material layers into art/textures/raw/ (Git ignores that folder).
// All are CC0 from Poly Haven (https://polyhaven.com/license). The list is art/textures/sources.csv.
//   node tools/get-textures.mjs      then: blender -b --factory-startup -P tools/blender/textures.py
import { mkdirSync, writeFileSync, existsSync } from "node:fs";
import { join } from "node:path";
import { readFileSync } from "node:fs";
import { dirname } from "node:path";
import { fileURLToPath } from "node:url";
const root = dirname(dirname(fileURLToPath(import.meta.url))), out = join(root, "art", "textures", "raw");
const ids = readFileSync(join(root, "art", "textures", "sources.csv"), "utf8").split(/\r?\n/).slice(1).filter(Boolean).map(line => line.split(",")[0]);
const get = async url => { const r = await fetch(url, { headers: { "User-Agent": "asset-check" } }); if (!r.ok) throw new Error(url + " " + r.status); return r; };
for (const id of ids) {
  const files = await (await get("https://api.polyhaven.com/files/" + id)).json();
  const dir = join(out, id); mkdirSync(dir, { recursive: true });
  for (const [map, short] of [["Diffuse", "diff"], ["nor_gl", "nor"], ["Rough", "rough"], ["Displacement", "disp"], ["AO", "ao"], ["arm", "arm"]]) {
    const f = files[map]?.["1k"]?.jpg ?? files[map]?.["1k"]?.png; if (!f) { if (map != "arm" && map != "AO") console.log(id, "has no", map); continue; }
    const to = join(dir, short + "." + f.url.split(".").pop()); if (existsSync(to)) continue;
    writeFileSync(to, Buffer.from(await (await get(f.url)).arrayBuffer()));
  }
  console.log("ok", id);
}

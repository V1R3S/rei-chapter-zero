// Serves a Unity web build on this computer only, so we can test it in a browser.
// Usage: node tools/serve-web-build.mjs [folder] [port]
import { createServer } from "node:http";
import { createReadStream, existsSync, statSync } from "node:fs";
import { extname, join, resolve, sep } from "node:path";

const root = resolve(process.argv[2] ?? "builds/web");
const port = Number(process.argv[3] ?? 8123);

const types = {
  ".html": "text/html", ".js": "text/javascript", ".css": "text/css",
  ".wasm": "application/wasm", ".json": "application/json",
  ".png": "image/png", ".jpg": "image/jpeg", ".ico": "image/x-icon", ".svg": "image/svg+xml",
};
const encodings = { ".br": "br", ".gz": "gzip" };

createServer((req, res) => {
  let path;
  try {
    path = resolve(join(root, decodeURIComponent(new URL(req.url, "http://localhost").pathname)));
  } catch {
    res.writeHead(400).end();
    return;
  }
  // Never serve anything outside the build folder.
  if (path !== root && !path.startsWith(root + sep)) { res.writeHead(403).end(); return; }
  if (existsSync(path) && statSync(path).isDirectory()) path = join(path, "index.html");
  if (!existsSync(path)) { res.writeHead(404).end("Not found"); return; }

  // Unity's compressed files end in .br or .gz. The browser unpacks them if we say so.
  const encoding = encodings[extname(path)];
  const realName = encoding ? path.slice(0, -3) : path;
  const headers = {
    "Content-Type": types[extname(realName)] ?? "application/octet-stream",
    "Content-Length": statSync(path).size,
    "Cache-Control": "no-store",
  };
  if (encoding) headers["Content-Encoding"] = encoding;
  res.writeHead(200, headers);
  createReadStream(path).pipe(res);
}).listen(port, "127.0.0.1", () => console.log(`Serving ${root} at http://localhost:${port}`));

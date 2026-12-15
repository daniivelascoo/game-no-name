#!/usr/bin/env node
// PostToolUse (Edit|Write|MultiEdit): comprueba las reglas de capas de docs/arquitectura.md en el archivo editado.
// Si se rompen, devuelve el problema a Claude (código 2) para que lo corrija en el acto.
import { readFileSync, existsSync } from "node:fs";

const RULES = [
  { layer: "src/Domain/", forbidden: [/^\s*using\s+Godot\b/m, /LaUltimaLlama\.(Application|Infrastructure|Game)\b/],
    why: "Domain es C# puro: no usa Godot ni otros proyectos." },
  { layer: "src/Application/", forbidden: [/^\s*using\s+Godot\b/m, /LaUltimaLlama\.(Infrastructure|Game)\b/],
    why: "Application solo usa Domain; lo externo entra por puertos (Ports/)." },
  { layer: "src/Infrastructure/", forbidden: [/^\s*using\s+Godot\b/m, /LaUltimaLlama\.Game\b/],
    why: "Infrastructure no conoce Godot ni la presentación." },
];
const RANDOM_IN_RUN = [/\bRandom\.Shared\b/, /\bGD\.Rand/];

const input = JSON.parse(await readStdin() || "{}");
const file = (input?.tool_input?.file_path ?? "").replace(/\\/g, "/");
if (!file.endsWith(".cs") || !existsSync(file)) process.exit(0);

const code = readFileSync(file, "utf8");
const problems = [];
for (const rule of RULES) {
  if (!file.includes(rule.layer)) continue;
  for (const pattern of rule.forbidden)
    if (pattern.test(code)) problems.push(`${rule.why} (encontrado ${pattern})`);
}
if (file.includes("src/Domain/") || file.includes("src/Application/")) {
  for (const pattern of RANDOM_IN_RUN)
    if (pattern.test(code)) problems.push(`Aleatoriedad fuera de la semilla (${pattern}). Usa un Random derivado de la semilla de la expedición.`);
}

if (problems.length) {
  console.error(`Reglas de arquitectura en ${file}:\n- ${problems.join("\n- ")}\nVer docs/arquitectura.md.`);
  process.exit(2);
}

function readStdin() {
  return new Promise(resolve => {
    let data = "";
    if (process.stdin.isTTY) return resolve("");
    process.stdin.setEncoding("utf8");
    process.stdin.on("data", c => (data += c));
    process.stdin.on("end", () => resolve(data));
  });
}

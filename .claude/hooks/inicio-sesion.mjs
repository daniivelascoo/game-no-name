#!/usr/bin/env node
// SessionStart: da a Claude el contexto mínimo al empezar: rama, estado del árbol y deuda abierta del diseño.
import { execSync } from "node:child_process";
import { readFileSync, existsSync } from "node:fs";
import { join } from "node:path";

const root = process.env.CLAUDE_PROJECT_DIR || process.cwd();
const run = cmd => { try { return execSync(cmd, { cwd: root, stdio: ["ignore", "pipe", "ignore"] }).toString().trim(); } catch { return ""; } };

const branch = run("git branch --show-current");
const dirty = run("git status --porcelain").split("\n").filter(Boolean).length;
const lines = [
  `La Última Llama · rama actual: ${branch || "(desconocida)"}${dirty ? ` · ${dirty} archivos con cambios` : ""}`,
];
if (["main", "develop"].includes(branch))
  lines.push("Estás en una rama protegida: antes de cambiar nada, crea feature/<id>-<descripcion> desde develop (skill flujo-git).");

const estado = join(root, "docs/diseno/estado.md");
if (existsSync(estado)) {
  const debt = readFileSync(estado, "utf8").split("\n").filter(l => l.startsWith("|") && l.includes("⚠️")).length;
  if (debt) lines.push(`Hay ${debt} contradicciones abiertas entre el código y el GDD (docs/diseno/estado.md, «Deuda»).`);
}
lines.push("El diseño manda: docs/diseno/GDD.md. Si una tarea lo contradice o no está cubierta, pregunta al autor.");
console.log(lines.join("\n"));

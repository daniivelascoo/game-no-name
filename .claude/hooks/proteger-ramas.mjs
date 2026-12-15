#!/usr/bin/env node
// PreToolUse (Bash): hace cumplir el flujo develop → feature/<id>-<descripcion> → PR → develop → main.
// Bloquea (código 2) commits, merges y push directos a main o develop, push forzados a esas ramas
// y ramas nuevas con un nombre fuera del formato. Ver docs/flujo-de-trabajo.md.
import { execSync } from "node:child_process";

const PROTECTED = ["main", "develop"];
const BRANCH_FORMAT = /^(feature|fix)\/\d{2}-[a-z0-9]+(-[a-z0-9]+)*$/;

const input = JSON.parse(await readStdin() || "{}");
const command = input?.tool_input?.command ?? "";
if (!/\bgit\b/.test(command)) process.exit(0);

const cwd = input.cwd || process.cwd();
const current = currentBranch(cwd);
const problems = [];

for (const part of command.split(/&&|\|\||;|\n/).map(s => s.trim()).filter(Boolean)) {
  const git = part.match(/\bgit\s+(?:-C\s+\S+\s+)?(.*)$/);
  if (!git) continue;
  const args = git[1];

  if (/^(commit|cherry-pick|am|revert)\b/.test(args) && PROTECTED.includes(current))
    problems.push(`No se hace «git ${args.split(" ")[0]}» en ${current}. Crea una rama: git switch -c feature/<id>-<descripcion>`);

  if (/^merge\b/.test(args) && PROTECTED.includes(current) && !/--ff-only/.test(args))
    problems.push(`No se hace merge local en ${current}: los cambios llegan por PR. Para actualizarla usa «git pull --ff-only».`);

  if (/^rebase\b/.test(args) && PROTECTED.includes(current))
    problems.push(`No se hace rebase en ${current}.`);

  if (/^push\b/.test(args)) {
    const forced = /(^|\s)(-f|--force)(\s|$)/.test(args) || /\s\+\S+/.test(args);
    const targets = pushTargets(args, current);
    for (const t of targets.filter(t => PROTECTED.includes(t))) {
      problems.push(forced
        ? `Push forzado a ${t}: prohibido.`
        : `Push directo a ${t}: prohibido. Sube tu rama y abre una PR contra develop.`);
    }
    if (/--force(\s|$)/.test(args) && !/--force-with-lease/.test(args))
      problems.push("Usa --force-with-lease en lugar de --force, y solo en tu rama feature/fix.");
  }

  const created = args.match(/^(?:switch\s+(?:-c|-C|--create)|checkout\s+(?:-b|-B)|branch\s+(?!-[dDmM]))\s*(\S+)/);
  if (created && !BRANCH_FORMAT.test(created[1]) && !PROTECTED.includes(created[1]))
    problems.push(`Nombre de rama «${created[1]}» fuera del formato feature/<id>-<descripcion> o fix/<id>-<descripcion> (id de 2 cifras de docs/diseno/estado.md, en minúsculas, sin tildes).`);
}

if (problems.length) {
  console.error("Flujo de ramas (.claude/hooks/proteger-ramas.mjs):\n- " + problems.join("\n- "));
  process.exit(2);
}

function currentBranch(dir) {
  try { return execSync("git branch --show-current", { cwd: dir, stdio: ["ignore", "pipe", "ignore"] }).toString().trim(); }
  catch { return ""; }
}

// Ramas de destino de un «git push»: «origin rama», «origin a:b», «origin HEAD» o, sin refspec, la actual.
function pushTargets(args, current) {
  const words = args.split(/\s+/).slice(1).filter(w => !w.startsWith("-"));
  const refspecs = words.slice(1);
  if (refspecs.length === 0) return [current];
  return refspecs.map(r => {
    const dest = r.replace(/^\+/, "").split(":").pop();
    const name = dest.replace(/^refs\/heads\//, "");
    return name === "HEAD" ? current : name;
  });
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

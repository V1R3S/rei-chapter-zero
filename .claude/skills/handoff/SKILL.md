---
name: handoff
description: Updates docs/handoff.md so a new Claude Code or Codex session can continue without explanations. Use when Khaled asks for a handoff, when a gate or a larger job is finished, and before a long conversation ends.
---

# Handoff

1. Look at the facts, not at your memory: `git status -sb`, `git log --oneline -5`, `git diff --stat`, `docs/plan.md`. Run `node tools/check.mjs`, and the `game` check if something under `game/` changed.
2. Rewrite `docs/handoff.md` completely, with the same headings. Keep it under 40 lines. It describes today. History lives in Git, and reasons live in `docs/decisions.md`.
3. Write down what Khaled decided in this session and is not in `docs/decisions.md` yet, there.
4. The repo is public: no names of other people, no private paths, no addresses, no unpublished secrets.
5. Give Khaled this text to paste into a new session: "Read AGENTS.md and docs/handoff.md, then continue with the next step." Add in one sentence what that step is.

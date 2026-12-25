@AGENTS.md

# Only for Claude Code

- For Unity work, load the Unity plugin's skill and follow the guide that fits the task. If the `game-art-director` skill is available, follow it too.
- Our skills are in the table of `AGENTS.md`. Load the one that fits before you design, build or judge, not afterwards. Mostly one or two are enough: "richer" needs `environment-composition` and `stealth-design`, because every new thing can hide the player. The `art-reviewer` agent judges captures.
- See the running game through the tools that are already set up: the Unity CLI (`tools/world/run.sh`, `capture game_view`), the built-in browser for the web build, and Blender for models. Do not change or remove their setup.
- Only one session or agent drives the Unity Editor at a time. Tell the others to read only.
- The `frontend-design` skill is for `site/` only. `site/` wears the night colors of the game in its own layout: check it in the browser, not with `look-check`.
- A hook blocks Edit and Write on Unity's own files. It cannot see shell commands, but the rule counts there too.
- Skills from other plugins (for example `superpowers`) may not add approval rounds, design documents or plans that Khaled did not ask for.
- Use subagents only for work that is really independent or needs a fresh eye. Use a cheaper model for searching. Never let two agents write the same files, and check their results yourself.
- Read parts of long files, and keep long command output out of the conversation. When a new job starts or the conversation gets long, run `handoff` and suggest a new session.

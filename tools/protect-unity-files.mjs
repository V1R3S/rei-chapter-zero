// Claude Code runs this before every file edit. Exit code 2 blocks the edit.
let text = "";
for await (const part of process.stdin) text += part;

const file = JSON.parse(text).tool_input?.file_path ?? "";

if (/\.(unity|prefab|asset|meta|mat|controller|anim)$/i.test(file)) {
  console.error(
    `Blocked: ${file} belongs to Unity. Change it through the open Editor with the Unity CLI, so references do not break.`
  );
  process.exit(2);
}

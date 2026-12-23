#!/bin/bash
# Runs our world scripts in the open Unity Editor. Examples, from Git Bash:
#   tools/world/run.sh 'Map.Check()'                      measures the village, changes nothing
#   tools/world/run.sh 'Map.Build()'                      builds it again. Changes made by hand in the village are lost
#   tools/world/run.sh 'await Player.Run("wild", 60, 3)'  needs Play mode and: unity command editor set_auto_tick --enabled true
here="$(cd "$(dirname "$0")" && pwd)"; root="$here/../.."
# Without await Unity waits for a run that only goes on when Unity does: the Editor would be stuck for good.
case "$1" in *await*) ;; *Player.Run*) set -- "${1/Player.Run/await Player.Run}" "${@:2}" ;; esac
mkdir -p "$root/builds/check"; file="$root/builds/check/_world-$$.cs"
cat "$here/Kit.cs" "$here"/[A-JL-Z]*.cs > "$file"; printf '\nreturn %s;\n' "$1" >> "$file"
cd "$root/game" && unity command script eval --timeout "${2:-55}" --file "$(cygpath -m "$file")"; code=$?
rm -f "$file"; exit $code

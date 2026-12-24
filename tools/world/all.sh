#!/bin/bash
# Builds the whole world again, in the right order, and saves the scene. About two minutes. Changes made by hand in the scene are lost.
#   tools/world/all.sh           everything
#   tools/world/all.sh rules     only rules, ending, effects, shade
#   tools/world/all.sh finish    only the steps after the places: craft, rules, the ending, effects, shade. Use it after you built one place again
cd "$(dirname "$0")"; run="${RUN:-./run.sh}"
step() { local from=$(date +%s); out="$($run "$1" "${2:-100}" 2>&1 | grep -v "warning")" ; echo "$(( $(date +%s) - from )) s  $1: $(echo "$out" | tail -1 | cut -c1-200)"; if echo "$out" | grep -qE "error:|Exception"; then echo "$out" | grep -E "error:|Exception" | head -5; exit 1; fi; }
if [ "$1" != finish ] && [ "$1" != rules ]; then
  step 'Map.Frame()'; step 'Map.Colors() + Map.Paints()'; step 'Map.Build()'; step 'Map.Meadow()'; step 'Map.Gorge()'; step 'Map.Cave()'; step 'Map.Road()'
fi
if [ "$1" != rules ]; then step 'Map.Colors() + Map.Paints() + Map.Night()'
for place in Place_1_Village Place_2_Grass Place_3_Gorge Place_4_Cave Place_5_Road; do step "Map.Craft(\"$place\")"; done; fi
step 'Map.Rules()'; step 'Map.Craft("Far", false, "Edge of the terrace,Shoulder of our mountain,Stand-in: slope")'; step 'Map.End()'; step 'Map.Effects()'; step 'Map.Weather()'; step 'Map.Lost()'; step 'Map.Shade()'; step 'Map.Sound()'
(cd ../../game && unity command editor save_all >/dev/null 2>&1) && echo "saved"

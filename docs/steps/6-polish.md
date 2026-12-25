# Gate 6: Polish

Rewritten on 2026-12-24 for the game with five places. "You" is Khaled.

## Step 17. Make every action feel good

Everything you do gets an answer you can see within 0.1 s. The sounds are in as well (step 13), but this list is only about what you see.

| Action | See | Camera |
|---|---|---|
| Throw yourself | A short crouch, a stretch, dust behind you | Still: the lens never changes for a jump, a glide or a landing (Khaled saw it as an ugly zoom) |
| Land after a long fall | Squash, dust ring | Still |
| Glide | The ears open, lines of air. The first time a card says: hold Space | Follows softly |
| Hidden | The hero ducks and gets darker, the light passes over you | Still |
| The light sees you | Red light, the hero shakes | 2.5° closer, slowly |
| Caught | An eye closes around you. A sign shows who it was (a red lamp, or two eyes), a window goes dark, and the eight lanterns come down for a moment: one goes out | Still |
| Something follows you for the first time | Two dark bars, the rabbit stops and turns around | Turns to what stands behind you, and back: two seconds. The only time while you play (Khaled ordered it) |
| The last life lost | The last window of the village dies, and somebody else looks out of it | Its own view |
| The bus | You throw yourself in, the door closes, it drives | Goes to the seats |

Make it strong first, then take half away. The camera never shakes and nothing flashes, because that makes some people sick.

**Done when**

- [ ] You smile at least once in every run, even after the fiftieth time. **Waiting for Khaled**

## Step 18. Let strangers play

**Prepared, not done.** Only Khaled and the virtual player have played the whole game, no stranger yet. Watch above all if people understand the thing behind them: since 2026-12-25 no card says "Look behind you", only the short scene in the high grass. The sheet to print or copy: `docs/playtests/five-people.md`.

You cannot see your own game any more. They can.

- Send the link to five new people from the Discord. Friends are too kind.
- Ask them to share their screen. Then stay silent, also when it hurts.
- Fill in `docs/playtests/template.md` while they play.
- Ask three things after it: What was the goal? When did you feel clever? What annoyed you?
- Fix only what happened to two or more people. Fix one thing, then find five new people.

| Pass mark | If not |
|---|---|
| 4 of 5 finish without help | Look at the place where they stopped. Make the path lighter there |
| 3 of 5 press “Play again” by themselves | Show the time and the missing stars bigger at the end |
| Most need 3 to 5 minutes | Shorten the run that took longest |
| They keep 4 to 7 of their eight lives | Change the stops of the light, not its speed |

**Done when**

- [ ] All four marks are green in one round of five people. **Waiting for Khaled and five people**

## Step 19. The final build

After the deadline only technical fixes are allowed.

- Play the Windows download build from start to end, and run `node tools/windows-check.mjs`. It is the main version since 2026-12-24.
- Play the web build from start to end in Chrome, Edge and Firefox.
- Play on the laptop, once with a slow internet connection.
- No red line in the browser console.
- The web ZIP is under 100 MB (63.1 MB on 2026-12-24), and `index.html` is at the top level of it. The Windows ZIP had 120.6 MB on 2026-12-25. The 100 MB are the jam's limit for a web ZIP. A Windows ZIP goes behind a drive link, and no size is named for it (`submission/checklist.md`).
- Search the repo for `TODO-FILL`. Nothing may be left.
- Download the uploaded version again and play that one.

Paste into Claude Code:

```text
Do step 19 from docs/steps/6-polish.md. Go through the list, prove every line, and tell me plainly what you could not test.
```

**Details for Claude Code**

- Use the final web settings (Exceptions None) only after a full playthrough with Explicitly Thrown showed no exception.

**Done when**

- [ ] Every line is checked on the uploaded version, not on your own copy.

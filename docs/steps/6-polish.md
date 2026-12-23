# Gate 6: Polish

Made from the build guide on 2026-12-23. In these files "you" is Khaled. Inside a prompt "I" is Khaled too, everywhere else "I" is Claude in chat, who wrote the guide. The numbers are in `docs/game-design.md`. Check settings against the real project before you change them: if this file is wrong, say so and correct it here. When the gate is passed, write one devlog entry from `docs/devlog/000-template.md`.

## Step 17. Make every action feel good

Everything you do gets an answer you can see and hear within 0.1 s.

| Action | See | Hear | Camera |
|---|---|---|---|
| Land after a long fall | Squash, dust ring | Deep thump | 2 cm down, 0.1 s |
| Dash | Streaks, stretch | Whoosh | 6° wider, back in 0.2 s |
| Hidden just in time | The hero ducks, the light passes over you | Everything goes quiet for a moment | Still |
| The light sees you | Red, the hero shakes | Rising tone | 3% closer |
| Caught | Everything stops for 0.1 s, the house dies | Hit, glass | One short shake |
| Prize | Burst, big 0 | Three notes | Pulls back, then flies |
| Into the light in run 4 | The red turns gold | The melody starts | Turns around once |

Make it strong first, then take half away. Shake and flashes can be switched off.

Paste into Claude Code:

```text
Do step 17 from docs/steps/6-polish.md, one line of the table at a time. Record a clip before and after each change so I can compare them.
```

**Details for Claude Code**

- Shake only through Cinemachine Impulse. Freeze only through one time manager, with 50 to 100 ms of real time.
- Everything listens to events of `RunState`. No gameplay script calls an effect or a sound directly.

**Done when**

- [ ] You smile at least once in every run, even after the fiftieth time.

## Step 18. Let strangers play

You cannot see your own game any more. They can.

- Send the link to five new people from the Discord. Friends are too kind.
- Ask them to share their screen. Then stay silent, also when it hurts.
- Fill in `docs/playtests/template.md` while they play.
- Ask three things after it: What was the goal? When did you feel clever? What annoyed you?
- Fix only what happened to two or more people. Fix one thing, then find five new people.

| Pass mark | If not |
|---|---|
| 4 of 5 finish without help | Look at the place where they stopped. Make the path lighter there |
| 3 of 5 press “Play again” by themselves | Show the time and the lost lights bigger at the end |
| Most need 3 to 5 minutes | Shorten the run that took longest |
| They keep 4 to 7 lights | Change the stops of the light, not its speed |

**Done when**

- [ ] All four marks are green in one round of five people.

## Step 19. The final build

After the deadline only technical fixes are allowed.

- Play from start to end in Chrome, Edge and Firefox.
- Play on the laptop, once with a slow internet connection.
- No red line in the browser console.
- The ZIP is under 100 MB, and `index.html` is at the top level of it.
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

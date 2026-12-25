# The devlog on itch.io

Thirteen posts, ready to put on itch.io by hand. Each folder has the text (`post.md`) the pictures (`1-…jpg`, `2-…jpg`, `3-…jpg`) in the look of our page, and `cover.jpg` (1280 x 720) for the field "Cover image" of the post. The texts are short versions of [the entries](../../../docs/devlog/README.md), and every fact comes from there.

| | Post | Date of the entry | Pictures | Post type on itch.io |
|---|---|---|---|---|
| 00 | [An empty world](00-an-empty-world/post.md) | 22 December 2026 | 1 | Tech Discussion |
| 01 | [Finding the first idea](01-finding-the-first-idea/post.md) | 22 to 23 December 2026 | 1 | Game Design |
| 02 | [Fun with plain cubes](02-fun-with-plain-cubes/post.md) | 24 December 2026 | 1 | Game Design |
| 03 | [Choosing the look](03-choosing-the-look/post.md) | 24 December 2026 | 1 | Game Design |
| 04 | [One finished corner](04-one-finished-corner/post.md) | 24 December 2026 | 1 | General Update or Announcement |
| 05 | [Start to end](05-start-to-end/post.md) | 24 December 2026 | 3 | General Update or Announcement |
| 06 | [Polish](06-polish/post.md) | 24 December 2026 | 1 | General Update or Announcement |
| 07 | [Midnight Rain](07-midnight-rain/post.md) | 24 December 2026 | 2 | Game Design |
| 08 | [What Khaled saw](08-what-khaled-saw/post.md) | 24 December 2026 | 3 | Game Design |
| 09 | [Khaled's 35 points](09-khaleds-35-points/post.md) | 25 December 2026 | 3 | Game Design |
| 10 | [Borrowed shade](10-borrowed-shade/post.md) | 25 December 2026 | 3 | General Update or Announcement |
| 11 | [The first model from Tripo](11-the-first-model-from-tripo/post.md) | 25 December 2026 | 3 | Tech Discussion |
| 12 | [Thirty-nine models from Tripo](12-thirty-nine-models-from-tripo/post.md) | 25 December 2026 | 3 | Tech Discussion |

## How to post one

Start with 00 and end with 12, so that the newest post was also posted last. Nobody has tried these steps yet, so a button may have another name.

1. Open `post.md` as a finished page, not as code: on GitHub, or in VS Code with Ctrl+Shift+V. Then headings and lists come along when you copy.
2. On itch.io, open the dashboard, then the game, then "Devlog", and start a new post.
3. **Title:** the first line, for example "Devlog 07: Midnight Rain".
4. **Text:** paste the summary first, then everything under "Text". The words "Summary" and "Text" and the date stay out. The date is already in the first picture.
5. Every line like `[picture: 1-title.jpg]` is a place for a picture. Delete the line and upload that file there.
6. **Post type:** the last column of the table above. **Cover image:** `cover.jpg`. itch.io wants 16 to 9 there, and it cuts a taller picture.
7. Save it as a draft and look at it. Then publish it.

The short way, which Khaled chose on 2026-12-25: only the summary, then the pictures, then the last line with the link. Everything under "Text" stays out, and "Attachments" stays empty.

## Good to know

- The pictures are 1280 wide, like the ones on the page, and have its color `#0f2a33` around them. They melt into the page only if that is still "Background 2".
- A post says what was true on its date. "No Tripo model yet" in the older ones is right for that day.

## Build the pictures again

From the folder of the repository:

```
node media/itch/devlog/build.mjs
```

Only one post: `node media/itch/devlog/build.mjs 07`. It needs Edge or Chrome, and it says when a line is too wide or a picture has more than 1 MB.

Colors, letters and frames come from `media/itch/build.mjs`, the pictures inside the frames from `site/assets/devlog/`. A new post is a new entry in the list `posts` in `build.mjs` and a `post.md` beside the pictures.

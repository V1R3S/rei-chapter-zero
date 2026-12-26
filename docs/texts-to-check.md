# Texts to check

Every text of the game, 78 in all, copied from the code (`game/Assets/_Rei/Scripts/UI/Texts.cs`) on 2026-12-25: English, Arabic and Simplified Chinese. The gorge, the cave and the road of the night to 2026-12-26 brought no new text and changed none. **Later that day five came in: what the rabbit thinks, four times in the gates and once in the bus.** They stand right below, because they are the ones Khaled wants to rewrite.

Claude wrote the Arabic and the Chinese. **No native reader has checked them yet.** They will change later.

**To correct one:** write the new words into the last column, or just tell Claude the name in the first column and the new words.

## What the rabbit thinks in the four gates and in the bus

New on 2026-12-26. The English lines of the four gates are Khaled's first drafts, used as they are. The English of the fifth is a first draft by Claude: Khaled asked that the meaning is made clear for players who do not get it. He can rewrite it or refuse it. The Arabic and the Chinese are translations by Claude. One line in each gate and one in the bus, once in a game. The village itself has no line, because nothing follows you there yet.

**When you rewrite one:** never say what it is that follows the rabbit. Keep it short: a line stays 1.3 seconds and 0.06 more for each letter of the English text, about three seconds, in every language. `thought5` has the same room: the last picture waits until its line has gone (up to five seconds longer). After a change of a Chinese line the font file must be made again (`Map.Fonts()`), because it holds only the letters we use. Tell Claude, then it happens.

| Name in the code | Where it shows | English | Arabic | Chinese (Simplified) | Khaled's note |
|---|---|---|---|---|---|
| `thought1` | The village gate, where you first hear steps | Nobody is there. Nobody is ever there. | لا أحد هناك. لا أحد هناك أبدًا. | 那里没有人。从来都没有人。 |  |
| `thought2` | The mill, after you have seen it in the grass | It only stands still while I look. | لا يقف ساكنًا إلا وأنا أنظر إليه. | 只有我看着它，它才不动。 |  |
| `thought3` | The mouth of the cave, after it followed you across the gorge | It knows every step I take. | يعرف كل خطوة أخطوها. | 我走的每一步，它都知道。 |  |
| `thought4` | The mine door, after the cave | If I reach the bus, it stays here. | إن وصلتُ إلى الحافلة، سيبقى هنا. | 只要我赶到巴士，它就会留在这里。 |  |
| `thought5` | The bus, in the last picture, when the rabbit turns its head. It stands in the picture, just above the low bar | Nobody else can see it. | لا أحد غيري يراه. | 除了我，谁也看不见它。 |  |

## Title and settings

| Name in the code | English | Arabic | Chinese (Simplified) | Khaled's note |
|---|---|---|---|---|
| `start` | Click to start | انقر للبدء | 点击开始 |  |
| `skip` | Hold to skip | اضغط مطولًا للتخطي | 长按跳过 |  |
| `settings` | Settings | الإعدادات | 设置 |  |
| `credits` | Credits | الشكر والمصادر | 制作人员 |  |
| `back` | Back | رجوع | 返回 |  |
| `picture` | Picture | الصورة | 画面 |  |
| `pictureAuto` | Chooses by itself | تلقائي | 自动 |  |
| `pictureFine` | Fine | دقيقة | 精细 |  |
| `pictureFast` | Fast | سريعة | 流畅 |  |
| `quit` | Quit | خروج | 退出 |  |
| `toTitle` | Back to the title | العودة إلى البداية | 返回标题 |  |
| `screen` | Screen | الشاشة | 屏幕 |  |
| `screenFull` | Full | كاملة | 全屏 |  |
| `screenWindow` | Window | نافذة | 窗口 |  |

## Credits

The game shows these nowhere today, so they can wait: `aiHead`, `aiUse`, `othersHead`, `othersUse`, `restHead`, `restUse`.

| Name in the code | English | Arabic | Chinese (Simplified) | Khaled's note |
|---|---|---|---|---|
| `madeBy` | A game by Team Rei, made for Tripothon S1.5. | لعبة من فريق Rei، صُنعت لمسابقة Tripothon S1.5. | Team Rei 为 Tripothon S1.5 制作的游戏。 |  |
| `aiHead` | How AI was used | كيف استُخدم الذكاء الاصطناعي | AI 的使用 |  |
| `aiUse` | The idea, the story and every final decision are ours. The code, the shaders and the programs that build our own models were written with Claude (Anthropic). The logo and the concept pictures were made with ChatGPT. Some 3D models were made with Tripo 3D, from pictures painted with ChatGPT. | الفكرة والقصة وكل قرار نهائي لنا. الشيفرة والمظللات والبرامج التي تبني نماذجنا كُتبت بمساعدة Claude (Anthropic). الشعار وصور التصوّر صُنعت بواسطة ChatGPT. بعض النماذج ثلاثية الأبعاد صُنعت بـ Tripo 3D من صور رسمها ChatGPT. | 创意、故事和所有最终决定都出自我们。代码、着色器和生成自制模型的程序由 Claude (Anthropic) 协助编写。标志和概念图由 ChatGPT 制作。部分 3D 模型由 Tripo 3D 根据 ChatGPT 绘制的图片制作。 |  |
| `creditsShort` | Idea, story and every final decision: Team Rei. Code and model programs were written with Claude, the logo and concept pictures with ChatGPT. | الفكرة والقصة وكل قرار نهائي: فريق Rei. كُتب الكود وبرامج النماذج مع Claude، والشعار وصور الأفكار مع ChatGPT. | 创意、故事和每个最终决定：Team Rei。代码和模型程序用 Claude 编写，标志和概念图用 ChatGPT 制作。 |  |
| `madeWithTripo` | 3D models made with Tripo 3D:  | نماذج ثلاثية الأبعاد صُنعت بـ Tripo 3D:  | 使用 Tripo 3D 制作的 3D 模型： |  |
| `modelsBy` | 3D models, CC BY 4.0, changed by us:  | نماذج ثلاثية الأبعاد، CC BY 4.0، عدّلناها:  | 3D 模型，CC BY 4.0，经我们修改： |  |
| `restShort` | Textures: Poly Haven. Sounds: freesound.org. Both CC0. | الخامات: Poly Haven. الأصوات: freesound.org. كلاهما CC0. | 贴图：Poly Haven。声音：freesound.org。均为 CC0。 |  |
| `moreAt` | For everything in full, visit the GitHub repo, the itch.io page or the official page: | لكل التفاصيل زر مستودع GitHub أو صفحة itch.io أو الصفحة الرسمية: | 完整内容请见 GitHub 仓库、itch.io 页面或官方页面： |  |
| `othersHead` | Models by other makers | نماذج من صنّاع آخرين | 其他作者的模型 |  |
| `othersUse` | Used under CC BY 4.0 and changed by Team Rei: size, fewer triangles, smaller pictures, new colors. | مستخدمة بموجب CC BY 4.0 وعدّلها فريق Rei: الحجم، مثلثات أقل، صور أصغر، ألوان جديدة. | 依据 CC BY 4.0 使用，并由 Team Rei 修改：尺寸、更少的三角形、更小的贴图、新的颜色。 |  |
| `restHead` | Textures, sounds, letters | الخامات والأصوات والخطوط | 贴图、声音、字体 |  |
| `restUse` | Textures: Poly Haven, CC0. Sounds: 56 recordings from freesound.org, all CC0. Letters: Baloo Bhaijaan 2 and ZCOOL KuaiLe, SIL Open Font License. Made with Unity and Blender. | الخامات: Poly Haven، ‏CC0. الأصوات: 56 تسجيلًا من freesound.org، كلها CC0. الخطوط: Baloo Bhaijaan 2 و ZCOOL KuaiLe، رخصة SIL Open Font. صُنعت باستخدام Unity و Blender. | 贴图：Poly Haven，CC0。声音：来自 freesound.org 的 56 段录音，均为 CC0。字体：Baloo Bhaijaan 2 和 ZCOOL KuaiLe，SIL 开放字体许可。使用 Unity 和 Blender 制作。 |  |

## Credits: the names of the Tripo models

They stand after the line `madeWithTripo`. In the code they are one list, `tripoModels`. The number is the place in it.

| Name in the code | English | Arabic | Chinese (Simplified) | Khaled's note |
|---|---|---|---|---|
| `tripoModels 1` | the telephone box | كشك الهاتف | 电话亭 |  |
| `tripoModels 2` | the clock tower | برج الساعة | 钟楼 |  |
| `tripoModels 3` | the six scarecrows | الفزّاعات الست | 六个稻草人 |  |
| `tripoModels 4` | the lantern posts | أعمدة الفوانيس | 灯柱 |  |
| `tripoModels 5` | the moon stall | كشك القمر | 月亮摊位 |  |
| `tripoModels 6` | the well | البئر | 水井 |  |
| `tripoModels 7` | the statue and its head | التمثال ورأسه | 雕像和它的头 |  |
| `tripoModels 8` | the lost toy rabbit | الأرنب اللعبة الضائع | 丢失的玩具兔 |  |
| `tripoModels 9` | the tree with the swing | شجرة الأرجوحة | 秋千树 |  |
| `tripoModels 10` | the small temple | المعبد الصغير | 小神庙 |  |
| `tripoModels 11` | the petrol pump | مضخة الوقود | 加油泵 |  |
| `tripoModels 12` | the mine cart | عربة المنجم | 矿车 |  |
| `tripoModels 13` | the mushrooms | الفطر | 蘑菇 |  |
| `tripoModels 14` | the ticket booth | كشك التذاكر | 售票亭 |  |
| `tripoModels 15` | the heap of luggage | كومة الأمتعة | 行李堆 |  |
| `tripoModels 16` | the hay wagon | عربة القش | 干草车 |  |
| `tripoModels 17` | the old van | الشاحنة القديمة | 旧面包车 |  |

## Keys and hints

The game shows these nowhere today, so they can wait: `move`, `jump`, `look`, `behind`, `mouse`.

**Not shown while the glide is switched off** (since 2026-12-26. Khaled keeps the new gorge, so it stays off): `glide`, `glideNew` and `space`, the key on the same card. They can wait too. If the glide comes back, they come back with it.

| Name in the code | English | Arabic | Chinese (Simplified) | Khaled's note |
|---|---|---|---|---|
| `lookBack` | Hold to look behind you | اضغط مطولاً لتنظر خلفك | 按住回头看 |  |
| `move` | Move | تحرّك | 移动 |  |
| `jump` | Jump | اقفز | 跳跃 |  |
| `look` | Look around | انظر حولك | 环顾四周 |  |
| `glide` (not shown now) | Hold in the air to glide | اضغط مطولًا في الهواء لتحلّق | 在空中按住即可滑翔 |  |
| `glideNew` (not shown now) | New: your ears can carry you | جديد: أذناك تحملانك | 新能力：耳朵能带你飞 |  |
| `behind` | Look behind you | انظر خلفك | 看看身后 |  |
| `space` (not shown now) | Space | المسافة | 空格 |  |
| `mouse` | Mouse | الفأرة | 鼠标 |  |

## Pause

The game shows this one nowhere today, so it can wait: `pause`.

| Name in the code | English | Arabic | Chinese (Simplified) | Khaled's note |
|---|---|---|---|---|
| `paused` | Paused | توقف مؤقت | 已暂停 |  |
| `goOn` | Continue | متابعة | 继续 |  |
| `startAgain` | Start again | ابدأ من جديد | 重新开始 |  |
| `sure` | Sure? Press again | متأكد؟ اضغط مرة أخرى | 确定吗？再按一次 |  |
| `pause` | Pause | إيقاف مؤقت | 暂停 |  |
| `sound` | Sound | الصوت | 声音 |  |
| `music` | Music | الموسيقى | 音乐 |  |
| `mouseSpeed` | Mouse speed | سرعة الفأرة | 鼠标速度 |  |

## The bus, the ending and the end card

The game shows this one nowhere today, so it can wait: `lightsSaved`.

**`everyoneThere` means more since 2026-12-26.** It is shown when all eight lights still burn. Now what follows you stands in the aisle at the end of that picture, and the sentence still stands under it, also under the last picture, where the rabbit turns its head. So "everyone" should work for both: all the guests, and the one that nobody invited. In that last picture `thought5` stands just above it, so the two are read together.

| Name in the code | English | Arabic | Chinese (Simplified) | Khaled's note |
|---|---|---|---|---|
| `comingSoon` | Chapter Zero. More is coming. | الفصل صفر. القادم أكثر. | 第零章。更多内容即将到来。 |  |
| `tease` | Next stop: Borrowed Shade. | المحطة التالية: ظلّ مُستعار. | 下一站：借来的阴影。 |  |
| `nightWon` | The night won | انتصر الليل | 黑夜赢了 |  |
| `everyWindowDark` | Every window is dark | كل النوافذ مظلمة | 所有的窗户都黑了 |  |
| `everyoneThere` | Everyone is on the bus | الجميع في الحافلة | 大家都上车了 |  |
| `emptySeat` | An empty seat never stays empty | المقعد الفارغ لا يبقى فارغًا | 空座位不会一直空着 |  |
| `mostDark` | Most of the windows are dark | معظم النوافذ مظلمة | 大多数窗户都黑了 |  |
| `playAgain` | Play again | العب مرة أخرى | 再玩一次 |  |
| `lightsSaved` | Lights saved | الأضواء التي أنقذتها | 留住的灯光 |  |
| `time` | Time | الوقت | 时间 |  |
| `best` | Best | الأفضل | 最佳 |  |
| `newBest` | Your best so far | أفضل نتيجة لك حتى الآن | 你的最好成绩 |  |

## The names of the languages

Each language calls itself by its own name, so these three are not translations.

| Name in the code | English | Arabic | Chinese (Simplified) | Khaled's note |
|---|---|---|---|---|
| `names` | English | العربية | 中文 |  |

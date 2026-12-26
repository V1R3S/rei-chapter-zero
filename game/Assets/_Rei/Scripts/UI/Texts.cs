using System;
using UnityEngine.UIElements;

namespace Rei
{
    public enum Language { English, Arabic, Chinese }

    /// <summary>
    /// Every word in the game, except its name: that is a picture, Logo.png, on the title and in the pause.
    /// Each line is English, Arabic, Simplified Chinese. Arabic and Chinese were written by Claude and still need a native reader.
    /// </summary>
    public static class Texts
    {
        static readonly string[]
            start = { "Click to start", "انقر للبدء", "点击开始" }, skip = { "Hold to skip", "اضغط مطولًا للتخطي", "长按跳过" },
            settings = { "Settings", "الإعدادات", "设置" }, credits = { "Credits", "الشكر والمصادر", "制作人员" }, back = { "Back", "رجوع", "返回" },
            picture = { "Picture", "الصورة", "画面" }, pictureAuto = { "Chooses by itself", "تلقائي", "自动" }, pictureFine = { "Fine", "دقيقة", "精细" }, pictureFast = { "Fast", "سريعة", "流畅" },
            quit = { "Quit", "خروج", "退出" }, toTitle = { "Back to the title", "العودة إلى البداية", "返回标题" }, screen = { "Screen", "الشاشة", "屏幕" }, screenFull = { "Full", "كاملة", "全屏" }, screenWindow = { "Window", "نافذة", "窗口" },
            madeBy = { "A game by Team Rei, made for Tripothon S1.5.", "لعبة من فريق Rei، صُنعت لمسابقة Tripothon S1.5.", "Team Rei 为 Tripothon S1.5 制作的游戏。" },
            aiHead = { "How AI was used", "كيف استُخدم الذكاء الاصطناعي", "AI 的使用" },
            aiUse = { "The idea, the story and every final decision are ours. The code, the shaders and the programs that build our own models were written with Claude (Anthropic). The logo and the concept pictures were made with ChatGPT. Some 3D models were made with Tripo 3D, from pictures painted with ChatGPT.",
                "الفكرة والقصة وكل قرار نهائي لنا. الشيفرة والمظللات والبرامج التي تبني نماذجنا كُتبت بمساعدة Claude (Anthropic). الشعار وصور التصوّر صُنعت بواسطة ChatGPT. بعض النماذج ثلاثية الأبعاد صُنعت بـ Tripo 3D من صور رسمها ChatGPT.",
                "创意、故事和所有最终决定都出自我们。代码、着色器和生成自制模型的程序由 Claude (Anthropic) 协助编写。标志和概念图由 ChatGPT 制作。部分 3D 模型由 Tripo 3D 根据 ChatGPT 绘制的图片制作。" },
            creditsShort = { "Idea, story and every final decision: Team Rei. Code and model programs were written with Claude, the logo and concept pictures with ChatGPT.", "الفكرة والقصة وكل قرار نهائي: فريق Rei. كُتب الكود وبرامج النماذج مع Claude، والشعار وصور الأفكار مع ChatGPT.", "创意、故事和每个最终决定：Team Rei。代码和模型程序用 Claude 编写，标志和概念图用 ChatGPT 制作。" },
            madeWithTripo = { "3D models made with Tripo 3D: ", "نماذج ثلاثية الأبعاد صُنعت بـ Tripo 3D: ", "使用 Tripo 3D 制作的 3D 模型：" },
            modelsBy = { "3D models, CC BY 4.0, changed by us: ", "نماذج ثلاثية الأبعاد، CC BY 4.0، عدّلناها: ", "3D 模型，CC BY 4.0，经我们修改：" },
            restShort = { "Textures: Poly Haven. Sounds: freesound.org. Both CC0.", "الخامات: Poly Haven. الأصوات: freesound.org. كلاهما CC0.", "贴图：Poly Haven。声音：freesound.org。均为 CC0。" },
            moreAt = { "For everything in full, visit the GitHub repo, the itch.io page or the official page:", "لكل التفاصيل زر مستودع GitHub أو صفحة itch.io أو الصفحة الرسمية:", "完整内容请见 GitHub 仓库、itch.io 页面或官方页面：" },
            comingSoon = { "Chapter Zero. More is coming.", "الفصل صفر. القادم أكثر.", "第零章。更多内容即将到来。" },
            tease = { "Next stop: Borrowed Shade.", "المحطة التالية: ظلّ مُستعار.", "下一站：借来的阴影。" },
            lookBack = { "Hold to look behind you", "اضغط مطولاً لتنظر خلفك", "按住回头看" },
            othersHead = { "Models by other makers", "نماذج من صنّاع آخرين", "其他作者的模型" },
            othersUse = { "Used under CC BY 4.0 and changed by Team Rei: size, fewer triangles, smaller pictures, new colors.", "مستخدمة بموجب CC BY 4.0 وعدّلها فريق Rei: الحجم، مثلثات أقل، صور أصغر، ألوان جديدة.", "依据 CC BY 4.0 使用，并由 Team Rei 修改：尺寸、更少的三角形、更小的贴图、新的颜色。" },
            restHead = { "Textures, sounds, letters", "الخامات والأصوات والخطوط", "贴图、声音、字体" },
            restUse = { "Textures: Poly Haven, CC0. Sounds: 56 recordings from freesound.org, all CC0. Letters: Baloo Bhaijaan 2 and ZCOOL KuaiLe, SIL Open Font License. Made with Unity and Blender.",
                "الخامات: Poly Haven، ‏CC0. الأصوات: 56 تسجيلًا من freesound.org، كلها CC0. الخطوط: Baloo Bhaijaan 2 و ZCOOL KuaiLe، رخصة SIL Open Font. صُنعت باستخدام Unity و Blender.",
                "贴图：Poly Haven，CC0。声音：来自 freesound.org 的 56 段录音，均为 CC0。字体：Baloo Bhaijaan 2 和 ZCOOL KuaiLe，SIL 开放字体许可。使用 Unity 和 Blender 制作。" },
            move = { "Move", "تحرّك", "移动" }, jump = { "Jump", "اقفز", "跳跃" }, look = { "Look around", "انظر حولك", "环顾四周" }, glide = { "Hold in the air to glide", "اضغط مطولًا في الهواء لتحلّق", "在空中按住即可滑翔" }, glideNew = { "New: your ears can carry you", "جديد: أذناك تحملانك", "新能力：耳朵能带你飞" }, behind = { "Look behind you", "انظر خلفك", "看看身后" },
            space = { "Space", "المسافة", "空格" }, mouse = { "Mouse", "الفأرة", "鼠标" },
            paused = { "Paused", "توقف مؤقت", "已暂停" }, goOn = { "Continue", "متابعة", "继续" }, startAgain = { "Start again", "ابدأ من جديد", "重新开始" }, sure = { "Sure? Press again", "متأكد؟ اضغط مرة أخرى", "确定吗？再按一次" }, pause = { "Pause", "إيقاف مؤقت", "暂停" },
            sound = { "Sound", "الصوت", "声音" }, music = { "Music", "الموسيقى", "音乐" }, mouseSpeed = { "Mouse speed", "سرعة الفأرة", "鼠标速度" },
            nightWon = { "The night won", "انتصر الليل", "黑夜赢了" },
            everyWindowDark = { "Every window is dark", "كل النوافذ مظلمة", "所有的窗户都黑了" },
            everyoneThere = { "Everyone is on the bus", "الجميع في الحافلة", "大家都上车了" }, emptySeat = { "An empty seat never stays empty", "المقعد الفارغ لا يبقى فارغًا", "空座位不会一直空着" }, mostDark = { "Most of the windows are dark", "معظم النوافذ مظلمة", "大多数窗户都黑了" },
            playAgain = { "Play again", "العب مرة أخرى", "再玩一次" }, lightsSaved = { "Lights saved", "الأضواء التي أنقذتها", "留住的灯光" }, time = { "Time", "الوقت", "时间" },
            best = { "Best", "الأفضل", "最佳" }, newBest = { "Your best so far", "أفضل نتيجة لك حتى الآن", "你的最好成绩" },
            // What the rabbit thinks in the four gates (Thoughts.cs). Khaled's first drafts of 2026-12-26. They never say what follows it.
            thought1 = { "Nobody is there. Nobody is ever there.", "لا أحد هناك. لا أحد هناك أبدًا.", "那里没有人。从来都没有人。" },
            thought2 = { "It only stands still while I look.", "لا يقف ساكنًا إلا وأنا أنظر إليه.", "只有我看着它，它才不动。" },
            thought3 = { "It knows every step I take.", "يعرف كل خطوة أخطوها.", "我走的每一步，它都知道。" },
            thought4 = { "If I reach the bus, it stays here.", "إن وصلتُ إلى الحافلة، سيبقى هنا.", "只要我赶到巴士，它就会留在这里。" },
            // The fifth thought, in the bus, when the rabbit turns its head (Khaled, 2026-12-26: clear enough for a player who did not get it, and still no name for it). A first draft.
            thought5 = { "Nobody else can see it.", "لا أحد غيري يراه.", "除了我，谁也看不见它。" },
            names = { "English", "العربية", "中文" };

        /// <summary>In an Arabic menu names and numbers still run from left to right. Call it for everything under this element.</summary>
        public static void Direct(VisualElement under) => under.Query<TextElement>().ForEach(one =>
        {
            bool arabic = false;
            foreach (char letter in one.text) arabic |= letter >= '\u0600' && letter <= '\u06FF';
            one.languageDirection = arabic ? LanguageDirection.RTL : LanguageDirection.LTR;
        });

        /// <summary>The player has picked another language.</summary>
        public static event Action Changed;

        public static Language Language
        {
            get => Options.Language;
            set { if (value == Options.Language) return; Options.Language = value; Changed?.Invoke(); }
        }

        /// <summary>How a language calls itself.</summary>
        public static string NameOf(Language language) => names[(int)language];

        /// <summary>The class in Screens.uss with the right font. Arabic also runs from right to left.</summary>
        public static string ClassOf(Language language) => language == Language.Arabic ? "arabic" : language == Language.Chinese ? "chinese" : "latin";

        static string In(string[] line) => line[(int)Language];

        public static string Start => In(start);
        public static string Skip => In(skip);
        public static string Settings => In(settings);
        public static string Credits => In(credits);
        public static string Back => In(back);
        public static string Picture => In(picture);
        public static string Quit => In(quit);
        public static string ToTitle => In(toTitle);
        public static string Screen => In(screen);
        public static string ScreenIs(bool full) => In(full ? screenFull : screenWindow);
        public static string PictureIs(int wish) => In(wish == 1 ? pictureFine : wish == 2 ? pictureFast : pictureAuto);
        public static string MadeBy => In(madeBy);
        public static string AiHead => In(aiHead);
        public static string AiUse => In(aiUse);
        public static string OthersHead => In(othersHead);
        public static string CreditsShort => In(creditsShort);
        public static string ModelsBy => In(modelsBy);
        public static string MadeWithTripo => In(madeWithTripo);
        /// <summary>What was made with Tripo 3D and stands in the game. Empty until the first such model is in: the credits never claim what is not true.</summary>
        /// Every name here has its link and its pictures in tripo/README.md and its line in docs/asset-log.csv (tools/check.mjs looks).
        public static string[] TripoModels => System.Array.ConvertAll(tripoModels, In);
        static readonly string[][] tripoModels =
        {
            new[] { "the telephone box", "كشك الهاتف", "电话亭" },
            new[] { "the clock tower", "برج الساعة", "钟楼" },
            new[] { "the six scarecrows", "الفزّاعات الست", "六个稻草人" },
            new[] { "the lantern posts", "أعمدة الفوانيس", "灯柱" },
            new[] { "the moon stall", "كشك القمر", "月亮摊位" },
            new[] { "the well", "البئر", "水井" },
            new[] { "the statue and its head", "التمثال ورأسه", "雕像和它的头" },
            new[] { "the lost toy rabbit", "الأرنب اللعبة الضائع", "丢失的玩具兔" },
            new[] { "the tree with the swing", "شجرة الأرجوحة", "秋千树" },
            new[] { "the small temple", "المعبد الصغير", "小神庙" },
            new[] { "the petrol pump", "مضخة الوقود", "加油泵" },
            new[] { "the mine cart", "عربة المنجم", "矿车" },
            new[] { "the mushrooms", "الفطر", "蘑菇" },
            new[] { "the ticket booth", "كشك التذاكر", "售票亭" },
            new[] { "the heap of luggage", "كومة الأمتعة", "行李堆" },
            new[] { "the hay wagon", "عربة القش", "干草车" },
            new[] { "the old van", "الشاحنة القديمة", "旧面包车" },
        };
        public static string RestShort => In(restShort);
        public static string MoreAt => In(moreAt);
        public static string ComingSoon => In(comingSoon);
        /// <summary>One line after it: the name of what comes next (docs/stage-2.md).</summary>
        public static string Tease => In(tease);
        public static string LookBack => In(lookBack);
        public static string OthersUse => In(othersUse);
        public static string RestHead => In(restHead);
        public static string RestUse => In(restUse);
        /// <summary>The models of other makers that are in the game: title, maker. The same list as LICENSE-ASSETS.md. Names stay as their makers wrote them.</summary>
        public static readonly (string title, string maker, string link)[] Others =
        {
            ("Stylized Well", "misiek13 (Michał Solarek)", "sketchfab.com/misiek13"), ("Stylized Mushroom (2)", "a_wilczek (Agata Wilczek)", "sketchfab.com/a_wilczek"),
            ("Stylized Minecart", "Skylar Muffin", "sketchfab.com/boopdesignstudio"), ("Stylized Crystals", "Citron Legacy", "sketchfab.com/CitronLegacy"),
            ("Handpainted Tree Pack", "rudolfs", "sketchfab.com/rudolfs"), ("Stylized Rocks and Cliffs Pack", "3dmarkus.art", "sketchfab.com/3dmarkus.art"),
            ("Medieval Market Asset Pack", "vmatthew", "sketchfab.com/vmatthew"), ("Stylized Medieval House | FREE", "Sem", "sketchfab.com/Sem-Hofstede"),
        };
        public static string Move => In(move);
        public static string Jump => In(jump);
        public static string Look => In(look);
        public static string Glide => In(glide);
        /// <summary>The line over the glide card: you can do something new from here on.</summary>
        public static string GlideNew => In(glideNew);
        public static string Behind => In(behind);
        public static string Space => In(space);
        public static string Mouse => In(mouse);
        public static string Paused => In(paused);
        public static string Continue => In(goOn);
        public static string StartAgain => In(startAgain);
        /// <summary>Five of eight. With spaces an Arabic line would turn it into eight of five.</summary>
        public static string OutOf(int some, int all) => Language == Language.Arabic ? $"{some}/{all}" : $"{some} / {all}";
        /// <summary>Between two numbers in one line.</summary>
        public static string Dot => Language == Language.Arabic ? " \u200F–\u200F " : "  ·  ";
        public static string Sure => In(sure);
        public static string Pause => In(pause);
        public static string Sound => In(sound);
        public static string Music => In(music);
        public static string MouseSpeed => In(mouseSpeed);
        public static string NightWon => In(nightWon);
        public static string EveryWindowDark => In(everyWindowDark);
        /// <summary>One sentence about the seats in the bus.</summary>
        public static string Seats(int lights) => In(lights == RunState.AllLights ? everyoneThere : lights > 3 ? emptySeat : mostDark);
        /// <summary>What the rabbit thinks in a gate. 1: the village gate, 2: the mill, 3: the mouth of the cave, 4: the mine door. 5: in the bus, when it looks round.</summary>
        public static string Thought(int gate) => In(ThoughtOf(gate));
        static string[] ThoughtOf(int number) => number == 1 ? thought1 : number == 2 ? thought2 : number == 3 ? thought3 : number == 4 ? thought4 : thought5;
        /// <summary>How long a thought is, in letters of the English line: every language gets the same time.</summary>
        public static int ThoughtLength(int gate) => ThoughtOf(gate)[0].Length;
        public static string PlayAgain => In(playAgain);
        public static string LightsSaved => In(lightsSaved);
        public static string Time => In(time);
        public static string Best => In(best);
        public static string NewBest => In(newBest);
    }
}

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
            move = { "Move", "تحرّك", "移动" }, jump = { "Jump", "اقفز", "跳跃" }, look = { "Look around", "انظر حولك", "环顾四周" }, glide = { "Hold to glide", "اضغط مطولًا لتحلّق", "按住滑翔" }, behind = { "Look behind you", "انظر خلفك", "看看身后" },
            space = { "Space", "المسافة", "空格" }, mouse = { "Mouse", "الفأرة", "鼠标" },
            paused = { "Paused", "توقف مؤقت", "已暂停" }, goOn = { "Continue", "متابعة", "继续" }, startAgain = { "Start again", "ابدأ من جديد", "重新开始" }, sure = { "Sure? Press again", "متأكد؟ اضغط مرة أخرى", "确定吗？再按一次" }, pause = { "Pause", "إيقاف مؤقت", "暂停" },
            sound = { "Sound", "الصوت", "声音" }, music = { "Music", "الموسيقى", "音乐" }, mouseSpeed = { "Mouse speed", "سرعة الفأرة", "鼠标速度" },
            nightWon = { "The night won", "انتصر الليل", "黑夜赢了" },
            everyWindowDark = { "Every window is dark", "كل النوافذ مظلمة", "所有的窗户都黑了" },
            everyoneThere = { "Everyone is on the bus", "الجميع في الحافلة", "大家都上车了" }, emptySeat = { "An empty seat never stays empty", "المقعد الفارغ لا يبقى فارغًا", "空座位不会一直空着" }, mostDark = { "Most of the windows are dark", "معظم النوافذ مظلمة", "大多数窗户都黑了" },
            playAgain = { "Play again", "العب مرة أخرى", "再玩一次" }, lightsSaved = { "Lights saved", "الأضواء التي أنقذتها", "留住的灯光" }, time = { "Time", "الوقت", "时间" },
            best = { "Best", "الأفضل", "最佳" }, newBest = { "Your best so far", "أفضل نتيجة لك حتى الآن", "你的最好成绩" },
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
        public static string Move => In(move);
        public static string Jump => In(jump);
        public static string Look => In(look);
        public static string Glide => In(glide);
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
        public static string PlayAgain => In(playAgain);
        public static string LightsSaved => In(lightsSaved);
        public static string Time => In(time);
        public static string Best => In(best);
        public static string NewBest => In(newBest);
    }
}

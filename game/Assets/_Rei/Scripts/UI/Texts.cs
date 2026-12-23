namespace Rei
{
    /// <summary>
    /// Every word in the game, except its name: that is a picture, Logo.png, on the title and in the pause. The other languages from docs/game-design.md come here when there is a font that can
    /// show them and a native reader has checked them.
    /// </summary>
    public static class Texts
    {
        public const string Start = "Click to start", Move = "Move", Jump = "Jump", Look = "Look around", Glide = "Hold to glide";
        public const string Paused = "Paused", Continue = "Continue", StartAgain = "Start again", Sound = "Sound", MouseSpeed = "Mouse speed";
        public const string NightWon = "The night won";
        public const string PlayAgain = "Play again", LightsSaved = "Lights saved", Time = "Time", Best = "Best", NewBest = "Your best so far";
    }
}

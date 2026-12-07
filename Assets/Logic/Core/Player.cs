namespace Chmess.Logic
{
    /// <summary>선공 = 0, 후공 = 1.</summary>
    public enum Player
    {
        First = 0,
        Second = 1,
    }

    public static class PlayerExtensions
    {
        /// <summary>상대 진영.</summary>
        public static Player Other(this Player p) => p == Player.First ? Player.Second : Player.First;
    }
}

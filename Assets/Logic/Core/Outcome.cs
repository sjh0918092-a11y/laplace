using System;

namespace Chmess.Logic
{
    /// <summary>끝난 대국의 결과. 누가 이겼는지 또는 무승부.</summary>
    public readonly struct Outcome : IEquatable<Outcome>
    {
        // 1 = 선공 승, 2 = 후공 승, 3 = 무승부. default(Outcome)는 쓰지 않는다.
        private readonly byte code;

        private Outcome(byte code) => this.code = code;

        public static Outcome Win(Player winner) => new Outcome(winner == Player.First ? (byte)1 : (byte)2);
        public static Outcome Draw => new Outcome(3);

        public bool IsDraw => code == 3;

        /// <summary>이긴 쪽. 무승부면 null.</summary>
        public Player? Winner => code == 1 ? Player.First : code == 2 ? Player.Second : (Player?)null;

        public bool Equals(Outcome other) => code == other.code;
        public override bool Equals(object obj) => obj is Outcome o && Equals(o);
        public override int GetHashCode() => code;
        public static bool operator ==(Outcome a, Outcome b) => a.Equals(b);
        public static bool operator !=(Outcome a, Outcome b) => !a.Equals(b);

        public override string ToString() => IsDraw ? "Draw" : $"Win({Winner})";
    }
}

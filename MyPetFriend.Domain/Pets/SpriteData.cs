using System.Numerics;

namespace MyPetFriend.Domain.Pets
{
    public sealed class SpriteData
    {
        public string State { get => _state.ToLowerInvariant(); set => _state = value; }
        public string Sheet { get; set; }
        public int FrameWidth { get; set; }
        public int FrameHeight { get; set; }
        public int FrameCount { get; set; }
        public int FrameDuration { get; set; }
        public int LimitMin { get; set; }
        public int LimitMax { get; set; }
        public int Speed { get; set; }
        public Vector2 Pivot { get; set; }
        public float RecurrencePercentage { get; set; }

        private string _state = string.Empty;

    }
}

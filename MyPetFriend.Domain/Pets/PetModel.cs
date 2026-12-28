using MyPetFriend.Domain.Pets.Enums;

namespace MyPetFriend.Domain.Pets
{
    public class PetModel
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public string[] Speaks { get; set; } = Array.Empty<string>();
        public List<SpriteData> Sprites { get; set; } = new();
        public SpriteData CurrentSprite
        {
            get => _currentSprite;

            set
            {
                _currentSprite = value;

                if (_currentSprite.State == "walk")
                    SpriteDirection = new Random().NextInteger(0, 2) == 0 ? SpriteDirectionEnum.Left : SpriteDirectionEnum.Right;
                else
                    SpriteDirection = SpriteDirectionEnum.None;
            }
        }
        public SpriteDirectionEnum SpriteDirection { get; set; } = SpriteDirectionEnum.None;

        private SpriteData _currentSprite = new();

        public void MapFromManifest(ManifestModel manifest, string path)
        {
            Name = manifest.PetName;
            Path = path;
            Speaks = manifest.Speaks;
            Sprites = manifest.Sprites.ToList();
            CurrentSprite = manifest.Sprites.FirstOrDefault(x => x.State.ToLower() == "idle") ?? new();
            SpriteDirection = SpriteDirectionEnum.None;
        }
    }
}

namespace MyPetFriend.Domain.Pets
{
    public sealed class ManifestModel
    {
        public string PetName { get; set; }
        public string[] Speaks { get; set; }
        public IEnumerable<SpriteData> Sprites { get; set; }
    }
}

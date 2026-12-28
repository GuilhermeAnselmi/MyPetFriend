using MyPetFriend.Domain.Interfaces.Services.Pets;
using MyPetFriend.Domain.Pets;
using Newtonsoft.Json;

namespace MyPetFriend.Service.Services.Pets
{
    public sealed class PetsService : IPetsService
    {
        public PetModel Pet { get; private set; } = new();

        private readonly string _petsPath;
        private readonly string _manifestName = "Manifest.json";

        public PetsService(string petsPath)
        {
            _petsPath = petsPath;
        }

        public IEnumerable<string> GetPets()
        {
            var pets = Directory.GetDirectories(_petsPath)
                .Where(path =>
                {
                    var manifestPath = Path.Combine(path, _manifestName);
                    return File.Exists(manifestPath);
                })
                .Select(path =>
                {
                    return path.Split("\\").Last();
                });

            return pets ?? new List<string>();
        }

        public void LoadPet(string name)
        {
            try
            {
                var manifestPath = Path.Combine(_petsPath, name, _manifestName);
                var manifest = File.ReadAllText(manifestPath);
                var petManifest = JsonConvert.DeserializeObject<ManifestModel>(manifest) ?? new();

                Pet.MapFromManifest(petManifest, Path.Combine(_petsPath, name));
            }
            catch (Exception ex)
            {
                // Log
                Console.WriteLine($"Error loading pet '{name}': {ex.Message}");
            }
        }
    }
}

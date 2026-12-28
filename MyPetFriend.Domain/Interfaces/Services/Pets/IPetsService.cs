using MyPetFriend.Domain.Pets;

namespace MyPetFriend.Domain.Interfaces.Services.Pets
{
    public interface IPetsService
    {
        PetModel Pet { get; }

        IEnumerable<string> GetPets();
        void LoadPet(string name);
    }
}

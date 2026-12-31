using MyPetFriend.Domain.Models.Config;

namespace MyPetFriend.Domain.Interfaces.Services.Config
{
    public interface IConfigService
    {
        Task<ConfigModel> GetConfigAsync();
        Task SaveConfigAsync(ConfigModel config);
    }
}

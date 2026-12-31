using MyPetFriend.Domain.Interfaces.Services.Config;
using MyPetFriend.Domain.Models.Config;
using Newtonsoft.Json;

namespace MyPetFriend.Service.Services.Config
{
    public sealed class ConfigService : IConfigService
    {
        private readonly string _configPath;

        public ConfigService(string path)
        {
            _configPath = Path.Combine(path, "config.json");
        }

        private void CreateFile()
        {
            if (!File.Exists(_configPath))
                File.Create(_configPath).Close();
        }

        public async Task<ConfigModel> GetConfigAsync()
        {
            CreateFile();

            var json = await File.ReadAllTextAsync(_configPath);

            var config = JsonConvert.DeserializeObject<ConfigModel>(json);

            return config;
        }

        public async Task SaveConfigAsync(ConfigModel config)
        {
            CreateFile();

            var json = JsonConvert.SerializeObject(config);

            File.WriteAllText(_configPath, json);
        }
    }
}

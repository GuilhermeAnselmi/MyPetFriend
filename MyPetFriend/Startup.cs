using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyPetFriend.Domain.Interfaces.External;
using MyPetFriend.Domain.Interfaces.Services.Config;
using MyPetFriend.Domain.Interfaces.Services.Pets;
using MyPetFriend.Domain.Interfaces.Services.Window;
using MyPetFriend.Infrastructure.External;
using MyPetFriend.Service.Background;
using MyPetFriend.Service.Services.Config;
using MyPetFriend.Service.Services.Pets;
using MyPetFriend.Service.Services.Window;
using MyPetFriend.UI;
using MyPetFriend.UI.GUI;
using MyPetFriend.UI.GUI.Menu;
using MyPetFriend.UI.GUI.Pets;

namespace MyPetFriend
{
    internal static class Startup
    {
        public static IHostBuilder ConfigureServices(this IHostBuilder hostBuilder)
        {
            hostBuilder.ConfigureServices(services =>
            {
                services.AddSingleton<TrayApplicationContext>();

                services.AddHostedService<GuiBackground>();

                services.ConfigureGui();
                services.ConfigureServices();
                services.ConfigureInfrastructure();
            });

            return hostBuilder;
        }

        private static void ConfigureGui(this IServiceCollection services)
        {
            services.AddSingleton<MainGui>();

            services.AddSingleton<MainMenuGui>();

            services.AddSingleton<PetGui>();
        }

        private static void ConfigureServices(this IServiceCollection services)
        {
            services.AddSingleton<IPetsService, PetsService>(service =>
            {
                var petsPath = Path.Combine(AppContext.BaseDirectory, "Assets");
                return new PetsService(petsPath);
            });
            services.AddSingleton<IWindowService, WindowService>();
            services.AddSingleton<IConfigService, ConfigService>();
        }

        private static void ConfigureInfrastructure(this IServiceCollection services)
        {
            services.AddSingleton<IWindowed, Windowed>();
        }
    }
}

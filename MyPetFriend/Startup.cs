using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyPetFriend.Domain.Interfaces.Services.Pets;
using MyPetFriend.Service.Background;
using MyPetFriend.Service.Services.Pets;
using MyPetFriend.UI;
using MyPetFriend.UI.GUI;
using MyPetFriend.UI.Pets;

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

                services.ConfigurePetGui();
                services.ConfigureServices();
            });

            return hostBuilder;
        }

        private static void ConfigurePetGui(this IServiceCollection services)
        {
            services.AddTransient<MainGui>();
            services.AddTransient<PetGui>();
        }

        private static void ConfigureServices(this IServiceCollection services)
        {
            services.AddSingleton<IPetsService, PetsService>(service =>
            {
                var petsPath = Path.Combine(AppContext.BaseDirectory, "Assets");
                return new PetsService(petsPath);
            });
        }
    }
}

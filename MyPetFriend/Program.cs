using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyPetFriend.UI;

namespace MyPetFriend
{
    internal static class Program
    {
        [STAThread]
        static async Task Main(string[] args)
        {
            var host = Host.CreateDefaultBuilder(args)
                .ConfigureServices()
                .Build();

            ApplicationConfiguration.Initialize();
            await host.StartAsync();

            var trayContext = host.Services.GetRequiredService<TrayApplicationContext>();

            Application.Run(trayContext);

            await host.StopAsync();
        }
    }
}
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyPetFriend.UI;

namespace MyPetFriend
{
    internal static class Startup
    {
        public static IHostBuilder ConfigureServices(this IHostBuilder hostBuilder)
        {
            hostBuilder.ConfigureServices(services =>
            {
                services.AddSingleton<TrayApplicationContext>();
            });

            return hostBuilder;
        }
    }
}

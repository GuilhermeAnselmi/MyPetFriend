using Microsoft.Extensions.Hosting;
using MyPetFriend.UI.GUI;
using MyPetFriend.UI.Pets;

namespace MyPetFriend.Service.Background
{
    internal sealed class GuiBackground : BackgroundService
    {
        private readonly MainGui _mainGui;
        private readonly PetGui _petGui;

        public GuiBackground(MainGui mainGui, PetGui petGui)
        {
            _mainGui = mainGui;
            _petGui = petGui;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            //await _mainGui.Start();
            await _petGui.Start();
        }
    }
}

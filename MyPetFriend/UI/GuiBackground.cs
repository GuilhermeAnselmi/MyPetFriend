using Microsoft.Extensions.Hosting;
using MyPetFriend.UI.GUI;
using MyPetFriend.UI.Pets;

namespace MyPetFriend.Service.Background
{
    internal sealed class GuiBackground : BackgroundService
    {
        private readonly PetGui _petGui;

        public GuiBackground(MainGui mainGui, PetGui petGui)
        {
            _petGui = petGui;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await _petGui.Start();

            var shutdown = new TaskCompletionSource(
                TaskCreationOptions.RunContinuationsAsynchronously);

            using var registration = stoppingToken.Register(
                () => shutdown.TrySetResult());

            await shutdown.Task;

            _petGui.RequestClose();
        }
    }
}

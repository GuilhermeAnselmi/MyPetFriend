using Microsoft.Extensions.Hosting;
using MyPetFriend.UI.GUI;

namespace MyPetFriend.Service.Background
{
    internal sealed class GuiBackground : BackgroundService
    {
        private readonly MainGui _petGui;

        public GuiBackground(MainGui mainGui, MainGui petGui)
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

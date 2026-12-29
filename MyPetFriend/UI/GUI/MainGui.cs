using ClickableTransparentOverlay;
using MyPetFriend.Domain.Interfaces.UI;
using MyPetFriend.UI.GUI.Pets;

namespace MyPetFriend.UI.GUI
{
    internal sealed class MainGui : Overlay, IRendererContext
    {
        private volatile bool _closeRequested;

        private readonly PetGui _petGui;

        public MainGui(PetGui petGui) : base(
            Screen.PrimaryScreen!.Bounds.Width,
            Screen.PrimaryScreen!.Bounds.Height)
        {
            _petGui = petGui;
        }

        protected override Task PostInitialized()
        {
#if !DEBUG
            _windowService.HideFromTaskbar(window.Handle);
            _windowService.DefineTopMost(window.Handle, false);
#endif

            return base.PostInitialized();
        }

        public void RequestClose() => _closeRequested = true;

        protected override void Render()
        {
            if (_closeRequested)
            {
                Close();
                return;
            }

            _petGui.Update(this);
        }
    }
}

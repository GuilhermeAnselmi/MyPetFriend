using ClickableTransparentOverlay;
using MyPetFriend.Domain.Interfaces.Services.Window;
using MyPetFriend.Domain.Interfaces.UI;
using MyPetFriend.Service.Services.Window;
using MyPetFriend.UI.GUI.Menu;
using MyPetFriend.UI.GUI.Pets;

namespace MyPetFriend.UI.GUI
{
    internal sealed class MainGui : Overlay, IRendererContext
    {
        private readonly IWindowService _windowService;

        private volatile bool _closeRequested;

        private readonly PetGui _petGui;
        private readonly MainMenuGui _mainMenu;

        private bool _mainMenuOpened;
        private bool _mainMenuIsTopMost;

        public MainGui(IWindowService windowService, PetGui petGui, MainMenuGui mainMenu) : base(
            Screen.PrimaryScreen!.Bounds.Width,
            Screen.PrimaryScreen!.Bounds.Height)
        {
            _windowService = windowService;

            _petGui = petGui;
            _mainMenu = mainMenu;
        }

        protected override Task PostInitialized()
        {
            _mainMenuOpened = _mainMenu.Opened;

#if !DEBUG
            _windowService.HideFromTaskbar(window.Handle);
#endif
            _windowService.DefineTopMost(window.Handle, _mainMenu.IsTopMost);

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

            if (_mainMenu.IsTopMost != _mainMenuIsTopMost && !_mainMenu.Opened)
            {
                _windowService.DefineTopMost(window.Handle, _mainMenu.IsTopMost);
                _mainMenuIsTopMost = _mainMenu.IsTopMost;
            }

            if (_mainMenu.Opened != _mainMenuOpened && !_mainMenu.IsTopMost)
            {
                _windowService.DefineTopMost(window.Handle, _mainMenu.Opened);
                _mainMenuOpened = _mainMenu.Opened;
            }

            

            _mainMenu.Update();

            _petGui.Update(this);
        }
    }
}

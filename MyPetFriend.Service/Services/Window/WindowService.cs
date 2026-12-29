using MyPetFriend.Domain.Interfaces.External;
using MyPetFriend.Domain.Interfaces.Services.Window;

namespace MyPetFriend.Service.Services.Window
{
    public sealed class WindowService : IWindowService
    {
        private readonly IWindowed _windowed;

        public WindowService(IWindowed windowed)
        {
            _windowed = windowed;
        }

        public void DefineTopMost(nint handle, bool topMost) => _windowed.SetTopMost(handle, topMost);

        public void HideFromTaskbar(nint handle) => _windowed.HideFromTaskbar(handle);
    }
}

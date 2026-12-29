using MyPetFriend.Domain.Interfaces.External;

namespace MyPetFriend.Infrastructure.External
{
    public sealed class Windowed : IWindowed
    {
        public void SetTopMost(nint handle, bool topMost = false)
        {
            var insertAfter = topMost ? WinApi.HWND_TOPMOST : WinApi.HWND_NOTOPMOST;

            WinApi.SetWindowPos(handle, insertAfter, 0, 0, 0, 0, WinApi.SWP_NOMOVE | WinApi.SWP_NOSIZE | WinApi.SWP_NOACTIVATE);
        }
    }
}

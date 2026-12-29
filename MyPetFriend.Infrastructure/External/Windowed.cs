using MyPetFriend.Domain.Interfaces.External;

namespace MyPetFriend.Infrastructure.External
{
    public sealed class Windowed : IWindowed
    {
        private bool _topMost = true;

        public void SetTopMost(nint handle, bool topMost = false)
        {
            var insertAfter = topMost ? WinApi.HWND_TOPMOST : WinApi.HWND_NOTOPMOST;

            WinApi.SetWindowPos(handle, insertAfter, 0, 0, 0, 0, WinApi.SWP_NOMOVE | WinApi.SWP_NOSIZE | WinApi.SWP_NOACTIVATE);

            _topMost = false;
        }

        public void HideFromTaskbar(nint handle)
        {
            WinApi.ShowWindow(handle, WinApi.SW_HIDE);

            var exStyle = WinApi.GetWindowLongPtr(handle, WinApi.GWL_EXSTYLE).ToInt64();
            exStyle |= WinApi.WS_EX_TOOLWINDOW;
            exStyle &= ~WinApi.WS_EX_APPWINDOW;

            WinApi.SetWindowLongPtr(handle, WinApi.GWL_EXSTYLE, new IntPtr(exStyle));
            WinApi.ShowWindow(handle, WinApi.SW_SHOWNOACTIVATE);

            SetTopMost(handle, _topMost);
        }
    }
}

namespace MyPetFriend.Domain.Interfaces.Services.Window
{
    public interface IWindowService
    {
        void DefineTopMost(nint handle, bool topMost);
        void HideFromTaskbar(nint handle);
    }
}

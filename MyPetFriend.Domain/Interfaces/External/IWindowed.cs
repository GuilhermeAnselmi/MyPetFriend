namespace MyPetFriend.Domain.Interfaces.External
{
    public interface IWindowed
    {
        void SetTopMost(nint handle, bool topMost = false);
        void HideFromTaskbar(nint handle);
    }
}

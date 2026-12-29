namespace MyPetFriend.Domain.Interfaces.UI
{
    public interface IRendererContext
    {
        void AddOrGetImagePointer(string filePath, bool srgb, out IntPtr handle, out uint width, out uint height);
    }
}

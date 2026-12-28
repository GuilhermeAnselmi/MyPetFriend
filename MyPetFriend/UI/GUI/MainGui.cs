using ClickableTransparentOverlay;
using ImGuiNET;
using Silk.NET.Windowing;

namespace MyPetFriend.UI.GUI
{
    internal sealed class MainGui : Overlay
    {
        public MainGui()
        {

        }

        protected override Task PostInitialized()
        {
            var options = WindowOptions.Default with
            {
                IsVisible = false,
                API = GraphicsAPI.None
            };

            using var window = Window.Create(options);
            window.Initialize();

            var mainMonitor = Silk.NET.Windowing.Monitor.GetMainMonitor(window);

            Size = new Size(mainMonitor.Bounds.Size.X, mainMonitor.Bounds.Size.Y);
            Position = new Point(0, 0);
            FPSLimit = 60;

            return base.PostInitialized();
        }

        protected override void Render()
        {
            if (ImGui.BeginMainMenuBar())
            {
                if (ImGui.BeginMenu("App"))
                {
                    if (ImGui.MenuItem("Close"))
                    {
                        Environment.Exit(0);
                    }

                    ImGui.EndMenu();
                }


                ImGui.EndMainMenuBar();
            }
        }
    }
}

using ImGuiNET;
using MyPetFriend.Domain.Interfaces.Services.Pets;
using MyPetFriend.Domain.Pets;
using MyPetFriend.Service.Services.Pets;
using System.Numerics;

namespace MyPetFriend.UI.GUI.Menu
{
    internal sealed class MainMenuGui
    {
        public bool Opened { get; set; }
        public bool ConfigsOpened { get; private set; }
        public bool ConfigPetOpened { get; private set; }
        public bool IsTopMost { get => _isTopMost; }

        private readonly IPetsService _petsService;

        private PetModel _pet;
        private bool _isTopMost;

        public MainMenuGui(IPetsService petsService)
        {
            _petsService = petsService;
        }

        public void Update()
        {
            if (!Opened)
                return;

            _pet = _petsService.Pet;

            if (ImGui.BeginMainMenuBar())
            {
                ImGui.Text("My Pet Friend Menu");

                ImGui.SameLine(0, 50);

                DrawMenuApp();
                DrawMenuPet();

                if (ConfigsOpened)
                    DrawGuiConfigs();

                if (ConfigPetOpened)
                    DrawGuiConfigPet();

                ImGui.EndMainMenuBar();
            }
        }

        private void DrawMenuApp()
        {
            if (ImGui.BeginMenu("App"))
            {
                if (ImGui.MenuItem("Configs"))
                    ConfigsOpened = !ConfigsOpened;

                if (ImGui.MenuItem("Close Menu"))
                    Opened = false;

                ImGui.EndMenu();
            }
        }

        private void DrawMenuPet()
        {
            if (ImGui.BeginMenu("Pets"))
            {
                if (ImGui.BeginMenu("Change Pet"))
                {
                    var pets = _petsService.GetPets();

                    foreach (var pet in pets)
                    {
                        if (ImGui.MenuItem(pet))
                        {
                            _petsService.LoadPet(pet);
                        }
                    }

                    ImGui.EndMenu();
                }

                if (ImGui.MenuItem("Config Pet"))
                    ConfigPetOpened = !ConfigPetOpened;

                ImGui.EndMenu();
            }
        }

        private void DrawGuiConfigs()
        {
            ImGui.SetNextWindowSize(new Vector2(400, 500));
            ImGui.Begin("Configs", ImGuiWindowFlags.NoResize);

            ImGui.Text("Configurations");
            Separator();

            ImGui.Checkbox("Pet in Top Most###DefineTopMost", ref _isTopMost);

            ImGui.End();
        }

        private void DrawGuiConfigPet()
        {
            ImGui.SetNextWindowSize(new Vector2(400, 500));
            ImGui.Begin($"Config {_pet.Name}", ImGuiWindowFlags.MenuBar | ImGuiWindowFlags.NoResize);

            #region Infos
            ImGui.BeginGroup();

            ImGui.Text($"Name: {_pet.Name}");

            ImGui.Text($"Current State: {_pet.CurrentSprite.State}");

            ImGui.EndGroup();
            #endregion

            ImGui.Dummy(new(0, 15));

            if (ImGui.BeginTabBar("###ConfigTabs"))
            {
                if (ImGui.BeginTabItem("General"))
                {
                    DrawConfigPetGeneralTab();

                    ImGui.EndTabItem();
                }

                if (ImGui.BeginTabItem("States"))
                {
                    DrawConfigPetStatesTab();

                    ImGui.EndTabItem();
                }

                ImGui.EndTabBar();
            }

            ImGui.End();
        }

        private void DrawConfigPetGeneralTab()
        {
            ImGui.BeginGroup();

            ImGui.Text("General");
            ImGui.Dummy(new(0, 20));

            ImGui.EndGroup();
        }

        private void DrawConfigPetStatesTab()
        {
            #region States
            ImGui.BeginGroup();

            ImGui.Text("States");
            ImGui.Dummy(new(0, 20));

            foreach (var sprite in _pet.Sprites)
            {
                ImGui.Text(sprite.State);
                ImGui.Dummy(new(0, 5));
                ImGui.Text($"Duration: {sprite.FrameDuration}");
                ImGui.Text($"Resolution: {sprite.FrameWidth}x{sprite.FrameHeight}");
                ImGui.Text($"Frame Count: {sprite.FrameCount}");
                ImGui.Text($"Recurrence Percentage: {sprite.RecurrencePercentage}%");
                ImGui.Text($"Pivot: X {sprite.Pivot.X} ; Y {sprite.Pivot.Y}");

                Separator();
            }

            ImGui.EndGroup();
            #endregion
        }

        private void Separator()
        {
            ImGui.Dummy(new(0, 5));
            ImGui.Separator();
            ImGui.Dummy(new(0, 5));
        }
    }
}

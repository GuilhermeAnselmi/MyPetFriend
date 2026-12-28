using ClickableTransparentOverlay;
using ImGuiNET;
using MyPetFriend.Domain.Interfaces.Services.Pets;
using MyPetFriend.Domain.Pets;
using MyPetFriend.Domain.Pets.Enums;
using System.Numerics;

namespace MyPetFriend.UI.Pets
{
    internal sealed class PetGui : Overlay
    {
        private readonly IPetsService _petsService;

        private PetModel _pet;

        private float _deltaTime = 0f;

        private float _timeFrame = 0f;
        private int _frame = 1;

        private float _timeState = 0f;
        private float _stateLimit = 5f;

        private int _horizontal = 0;

        public PetGui(IPetsService petsService) : base(
            Screen.PrimaryScreen!.Bounds.Width,
            Screen.PrimaryScreen!.Bounds.Height)
        {
            _petsService = petsService;

            var pets = _petsService.GetPets();
            _petsService.LoadPet(pets.FirstOrDefault());
        }

        protected override void Render()
        {
            _pet = _petsService.Pet;

            _deltaTime = ImGui.GetIO().DeltaTime;

            Update();
        }

        private void Update()
        {
            // Logic
            UpdateFrames();
            UpdateState();
            MovePet();

            // Draw
            DrawPet();
        }

        private void UpdateFrames()
        {
            _timeFrame += _deltaTime;

            if (_timeFrame >= (float)_pet.CurrentSprite.FrameDuration / 1000)
            {
                _timeFrame = 0f;

                _frame = _frame >= _pet.CurrentSprite.FrameCount ? 1 : _frame + 1;
            }
        }

        private void UpdateState()
        {
            _timeState += _deltaTime;

            if (_timeState >= _stateLimit)
            {
                _timeState = 0f;

                var states = _pet.Sprites
                    .Where(x => x.State != _pet.CurrentSprite.State)
                    .Select(x => x.State);

                if (_pet.CurrentSprite.State != "idle")
                {
                    _pet.CurrentSprite = _pet.Sprites.First(x => x.State == "idle");

                    return;
                }

                var rand = new Random().NextInteger(0, states.Count());

                _pet.CurrentSprite = _pet.Sprites.First(x => x.State == states.ElementAt(rand));
                _stateLimit = new Random().NextInteger(_pet.CurrentSprite.LimitMin, _pet.CurrentSprite.LimitMax + 1);
            }
        }

        public void MovePet()
        {
            var current = _pet.CurrentSprite;

            if (_pet.SpriteDirection == SpriteDirectionEnum.None)
                return;


        }

        private void DrawPet()
        {
            var current = _pet.CurrentSprite;

            var path = Path.Combine(_pet.Path, current.Sheet);
            var u0 = _frame / (float)current.FrameCount;
            var u1 = (_frame + 1) / (float)current.FrameCount;

            var uv0 = new Vector2(u0, 0);
            var uv1 = new Vector2(u1, 1);

            var vp = ImGui.GetMainViewport();
            var groundY = vp.WorkSize.Y - 150;
            var position = new Vector2(_horizontal, groundY);

            AddOrGetImagePointer(path, false, out var texture, out _, out _);
            ImGui.GetBackgroundDrawList().AddImage(texture, position, position + new Vector2(current.FrameHeight, current.FrameWidth), uv0, uv1);
        }
    }
}

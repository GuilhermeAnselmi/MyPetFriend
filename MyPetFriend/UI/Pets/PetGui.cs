using ClickableTransparentOverlay;
using ImGuiNET;
using MyPetFriend.Domain.Interfaces.Services.Pets;
using MyPetFriend.Domain.Interfaces.Services.Window;
using MyPetFriend.Domain.Pets;
using MyPetFriend.Domain.Pets.Enums;
using MyPetFriend.Service.Services.Window;
using System.Numerics;

namespace MyPetFriend.UI.Pets
{
    internal sealed class PetGui : Overlay
    {
        private readonly IPetsService _petsService;
        private readonly IWindowService _windowService;

        private PetModel _pet;

        private float _deltaTime = 0f;

        private float _timeFrame = 0f;
        private int _frame = 1;

        private float _timeState = 0f;
        private float _stateLimit = 5f;

        private float _horizontal = 0;

        public PetGui(IPetsService petsService, IWindowService windowService) : base(
            Screen.PrimaryScreen!.Bounds.Width,
            Screen.PrimaryScreen!.Bounds.Height)
        {
            _petsService = petsService;
            _windowService = windowService;

            var pets = _petsService.GetPets();
            _petsService.LoadPet(pets.FirstOrDefault());
        }

        protected override Task PostInitialized()
        {
            _windowService.HideFromTaskbar(window.Handle);
            _windowService.DefineTopMost(window.Handle, false);

            return base.PostInitialized();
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

                if (_pet.CurrentSprite.State != "idle")
                {
                    _pet.CurrentSprite = _pet.Sprites.First(x => x.State == "idle");

                    return;
                }

                //var states = _pet.Sprites
                //    .Where(x => x.State != _pet.CurrentSprite.State)
                //    .Select(x => (State: x.State, RP: x.RecurrencePercentage))
                //    .OrderBy(x => x.RP)
                //    .ToList();

                //var walkState = states.FirstOrDefault(x => x == "walk");

                //if (walkState != null)
                //    states.Add(walkState);

                var states = _pet.Sprites
                    .Where(x => x.State != _pet.CurrentSprite.State)
                    .ToList();

                // Recurrence Percentage
                var sprite = PickByRecurrence(states);

                _pet.CurrentSprite = _pet.Sprites.First(x => x.State == sprite.State);
                _stateLimit = Random.Shared.Next(_pet.CurrentSprite.LimitMin, _pet.CurrentSprite.LimitMax + 1);

                //var rand = Random.Shared.Next(0, states.Count());

                //_pet.CurrentSprite = _pet.Sprites.First(x => x.State == states.ElementAt(rand));
                //_stateLimit = Random.Shared.Next(_pet.CurrentSprite.LimitMin, _pet.CurrentSprite.LimitMax + 1);
            }
        }

        private static SpriteData PickByRecurrence(List<SpriteData> sprites)
        {
            var total = 0f;
            SpriteData? lastPositive = null;

            foreach (var sprite in sprites)
            {
                if (sprite.RecurrencePercentage > 0f)
                {
                    total += sprite.RecurrencePercentage;
                    lastPositive = sprite;
                }
            }

            if (total <= 0f || lastPositive is null)
                return sprites[Random.Shared.Next(sprites.Count)];

            var rand = Random.Shared.NextSingle() * total;
            var acc = 0f;

            foreach (var sprite in sprites)
            {
                if (sprite.RecurrencePercentage <= 0f)
                    continue;

                acc += sprite.RecurrencePercentage;
                if (rand < acc)
                    return sprite;
            }

            return lastPositive;
        }

        private void MovePet()
        {
            var current = _pet.CurrentSprite;

            if (_pet.SpriteDirection == SpriteDirectionEnum.None)
                return;

            int horizontalDirection = 0;

            if (_pet.SpriteDirection == SpriteDirectionEnum.Left)
                horizontalDirection = -1;
            else if (_pet.SpriteDirection == SpriteDirectionEnum.Right)
                horizontalDirection = 1;

            _horizontal += horizontalDirection * current.Speed * _deltaTime;

            var vp = ImGui.GetMainViewport();

            if (_horizontal < 0)
            {
                _horizontal = 0;
                _pet.SpriteDirection = SpriteDirectionEnum.Right;
            }
            else if (_horizontal >= vp.WorkSize.X - current.FrameWidth)
            {
                _horizontal = vp.WorkSize.X - current.FrameWidth;
                _pet.SpriteDirection = SpriteDirectionEnum.Left;
            }

        }

        private void DrawPet()
        {
            var current = _pet.CurrentSprite;

            var path = Path.Combine(_pet.Path, current.Sheet);
            var u0 = _frame / (float)current.FrameCount;
            var u1 = (_frame + 1) / (float)current.FrameCount;

            var flip = _pet.SpriteDirection == SpriteDirectionEnum.Right;
            var uv0 = new Vector2(flip ? u1 : u0, 0);
            var uv1 = new Vector2(flip ? u0 : u1, 1);

            var vp = ImGui.GetMainViewport();
            var groundY = vp.WorkSize.Y - 150;
            var position = new Vector2(_horizontal, groundY);
            var petSize = new Vector2(current.FrameHeight, current.FrameWidth);

            AddOrGetImagePointer(path, false, out var texture, out _, out _);
            ImGui.GetBackgroundDrawList().AddImage(texture, position, position + petSize, uv0, uv1);
        }
    }
}

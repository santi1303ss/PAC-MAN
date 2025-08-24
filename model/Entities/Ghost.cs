using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Avalonia.Media.Imaging;
using Capstone.Models.Services;

namespace Capstone.Models.Entities
{
    public enum GhostColor
    {
        Red,    // Blinky
        Blue,   // Inky
        Pink,   // Pinky
        Orange  // Clyde
    }

    public enum GhostState
    {
        Normal,
        Scared,
        Dead
    }

    public class Ghost : IGameEntity
    {
        private readonly ISpriteLoader _spriteLoader;
        private readonly Random _random = new();
        
        private double _x;
        private double _y;
        private double _size = 20;
        private bool _isActive = true;
        private Direction _currentDirection = Direction.Right;
        private GhostColor _color;
        private GhostState _state = GhostState.Normal;
        private int _movementCounter = 0;
        private const int DirectionChangeInterval = 30;

        public double X
        {
            get => _x;
            set { if (Math.Abs(_x - value) > 0.001) { _x = value; OnPropertyChanged(); } }
        }

        public double Y
        {
            get => _y;
            set { if (Math.Abs(_y - value) > 0.001) { _y = value; OnPropertyChanged(); } }
        }

        public double Size
        {
            get => _size;
            set { if (Math.Abs(_size - value) > 0.001) { _size = value; OnPropertyChanged(); } }
        }

        public bool IsActive
        {
            get => _isActive;
            set { if (_isActive != value) { _isActive = value; OnPropertyChanged(); } }
        }

        public Direction CurrentDirection
        {
            get => _currentDirection;
            set
            {
                if (_currentDirection != value)
                {
                    _currentDirection = value;
                    OnPropertyChanged();
                }
            }
        }

        public GhostColor Color
        {
            get => _color;
            set
            {
                if (_color != value)
                {
                    _color = value;
                    UpdateSprite();
                    OnPropertyChanged();
                }
            }
        }

        public GhostState State
        {
            get => _state;
            set
            {
                if (_state != value)
                {
                    _state = value;
                    UpdateSprite();
                    OnPropertyChanged();
                }
            }
        }

        private Bitmap? _currentSprite;
        public Bitmap? CurrentSprite
        {
            get => _currentSprite;
            private set { if (_currentSprite != value) { _currentSprite = value; OnPropertyChanged(); } }
        }

        // Constructor inicial del fantasma
        public Ghost(ISpriteLoader spriteLoader, GhostColor color, double startX = 100, double startY = 100)
        {
            _spriteLoader = spriteLoader ?? throw new ArgumentNullException(nameof(spriteLoader));
            _color = color;
            X = startX;
            Y = startY;
            UpdateSprite();
        }

        // Estado del fantasma
        public void Update()
        {
            // Movimiento aleatorio
            _movementCounter++;
            
            if (_movementCounter >= DirectionChangeInterval)
            {
                ChangeDirectionRandomly();
                _movementCounter = 0;
            }
        }

        // Eleccion de la posicion
        public bool CanMoveTo(double x, double y)
        {
            return true;
        }

        private void ChangeDirectionRandomly()
        {
            var directions = new[] { Direction.Up, Direction.Down, Direction.Left, Direction.Right };
            CurrentDirection = directions[_random.Next(directions.Length)];
        }

        // Actualizar el sprite
        private void UpdateSprite()
        {
            string spriteName = GetSpriteNameForCurrentState();
            CurrentSprite = _spriteLoader.LoadSprite(spriteName);
        }

        // Sprite segun el estado
        private string GetSpriteNameForCurrentState()
        {
            if (State == GhostState.Scared)
            {
                return "scaredGhost";
            }

            return Color switch
            {
                GhostColor.Red => "redGhost",
                GhostColor.Blue => "blueGhost",
                GhostColor.Pink => "pinkGhost",
                GhostColor.Orange => "orangeGhost",
                _ => "redGhost"
            };
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

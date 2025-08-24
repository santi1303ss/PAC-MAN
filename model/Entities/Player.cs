using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Avalonia.Media.Imaging;
using Capstone.Models.Services;

namespace Capstone.Models.Entities
{
    public enum Direction
    {
        None,   // Estado base/inicial
        Right,
        Left,
        Up,
        Down
    }

    public class Player : IGameEntity
    {
        private readonly ISpriteLoader _spriteLoader;
        private readonly IAnimationController _animationController;
        
        private double _x;
        private double _y;
        private double _size = 19.5; // Tamano Pacman
        private bool _isActive = true;
        private Direction _currentDirection = Direction.None;
        private Direction _nextDirection = Direction.None;
        private bool _isMoving = false;
        private bool _mouthOpen = false;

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
                    UpdateSprite();
                    OnPropertyChanged();
                }
            }
        }

        public Direction NextDirection
        {
            get => _nextDirection;
            set { if (_nextDirection != value) { _nextDirection = value; OnPropertyChanged(); } }
        }

        public bool IsMoving
        {
            get => _isMoving;
            set
            {
                if (_isMoving != value)
                {
                    _isMoving = value;
                    OnPropertyChanged();
                    
                    if (_isMoving)
                        _animationController.StartAnimation(this);
                    else
                        _animationController.StopAnimation(this);
                }
            }
        }

        private Bitmap? _currentSprite;
        public Bitmap? CurrentSprite
        {
            get => _currentSprite;
            private set { if (_currentSprite != value) { _currentSprite = value; OnPropertyChanged(); } }
        }

        // Constructor inicial del jugador
        public Player(ISpriteLoader spriteLoader, IAnimationController animationController, double startX = 100, double startY = 100)
        {
            _spriteLoader = spriteLoader ?? throw new ArgumentNullException(nameof(spriteLoader));
            _animationController = animationController ?? throw new ArgumentNullException(nameof(animationController));
            
            X = startX;
            Y = startY;
            UpdateSprite();
        }

        // Actualiza el estado del jugador
        public void Update()
        {
            if (IsMoving)
            {
                // Alternar estado de la boca para animacion
                _mouthOpen = !_mouthOpen;
                UpdateSprite();
            }
        }

        // Verifica si puede moverse a esta posicion
        public bool CanMoveTo(double x, double y)
        {
            return true;
        }

        private void UpdateSprite()
        {
            string spriteName = GetSpriteNameForCurrentState();
            CurrentSprite = _spriteLoader.LoadSprite(spriteName);
        }

        private string GetSpriteNameForCurrentState()
        {
            if (!IsMoving || CurrentDirection == Direction.None)
            {
                return "pacman-base";
            }

            if (_mouthOpen)
            {
                return CurrentDirection switch
                {
                    Direction.Up => "pacman-up",
                    Direction.Down => "pacman-down",
                    Direction.Left => "pacman-left",
                    Direction.Right => "pacman-right",
                    _ => "pacman-base"
                };
            }
            else
            {
                return "pacman-base"; // Boca cerrada
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

using System;
using Avalonia.Threading;
using Capstone.Models.Entities;

namespace Capstone.Models.Services
{
    public class PlayerMovementController : IPlayerMovementController
    {
        private readonly ICollisionDetector _collisionDetector;
        private Entities.Player? _currentPlayer;
        private const double MovementSpeed = 3.0; // Velocidad Pac-Man

        public bool IsMoving { get; private set; }
        public event Action? MovementStopped;
        public event Action? MovementStarted;
        public event Action? PlayerMoved;

        public PlayerMovementController(ICollisionDetector collisionDetector)
        {
            _collisionDetector = collisionDetector ?? throw new ArgumentNullException(nameof(collisionDetector));
        }

        // Iniciar movimiento del jugador
        public void StartMovement(Player player, Entities.Direction direction)
        {
            if (player == null) return;

            player.NextDirection = direction;

            if (!IsMoving)
            {
                StartContinuousMovement(player);
            }
        }

        public void StopMovement()
        {
            IsMoving = false;
            
            if (_currentPlayer != null)
            {
                _currentPlayer.IsMoving = false;
                _currentPlayer.CurrentDirection = Entities.Direction.None;
            }
            
            MovementStopped?.Invoke();
        }

        public void UpdatePlayer()
        {
            if (_currentPlayer != null && IsMoving)
            {
                UpdateMovement(_currentPlayer, 1.0);
            }
        }

        // Direccion en cola
        public void QueueDirection(Player player, Entities.Direction direction)
        {
            if (player == null) return;

            player.NextDirection = direction;
        }

        private void UpdateMovement(Player player, double deltaTime)
        {
            if (player == null) return;

            if (player.NextDirection != Entities.Direction.None && 
                player.NextDirection != player.CurrentDirection)
            {
                if (CanMoveInDirection(player, player.NextDirection))
                {
                    player.CurrentDirection = player.NextDirection;
                    player.NextDirection = Entities.Direction.None;
                }
            }

            if (player.CurrentDirection != Entities.Direction.None && 
                CanMoveInDirection(player, player.CurrentDirection))
            {
                MovePlayerInDirection(player, player.CurrentDirection);
            }
            else
            {
                StopMovement();
            }
        }

        private void MoveInDirection(Entities.Player player, Entities.Direction direction, double deltaTime)
        {
            var (deltaX, deltaY) = GetMovementDelta(direction);
            player.X += deltaX * deltaTime;
            player.Y += deltaY * deltaTime;
        }

        public bool CanMoveInDirection(Player player, Entities.Direction direction)
        {
            if (player == null) return false;

            var (deltaX, deltaY) = GetMovementDelta(direction);
            double newX = player.X + deltaX;
            double newY = player.Y + deltaY;

            return _collisionDetector.CanMove(player, newX, newY);
        }

        private void StartContinuousMovement(Entities.Player player)
        {
            _currentPlayer = player;
            IsMoving = true;
            player.IsMoving = true;
            MovementStarted?.Invoke();
        }

        private void MovePlayerInDirection(Entities.Player player, Entities.Direction direction)
        {
            var (deltaX, deltaY) = GetMovementDelta(direction);
            player.X += deltaX;
            player.Y += deltaY;
            
            // Disparar evento de actualizacion de UI
            PlayerMoved?.Invoke();
        }

        private (double deltaX, double deltaY) GetMovementDelta(Entities.Direction direction)
        {
            return direction switch
            {
                Entities.Direction.Up => (0, -MovementSpeed),
                Entities.Direction.Down => (0, MovementSpeed),
                Entities.Direction.Left => (-MovementSpeed, 0),
                Entities.Direction.Right => (MovementSpeed, 0),
                _ => (0, 0)
            };
        }
    }
}

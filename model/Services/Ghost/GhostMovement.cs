using System;

namespace Capstone.Models.Services.Ghost
{
    public class GhostMovement : IGhostMovement
    {
        private ICollisionDetector? _collisionDetector;
        private const double GhostSpeed = 3.0;

        public void Initialize(ICollisionDetector collisionDetector)
        {
            _collisionDetector = collisionDetector;
        }

        public void UpdateGhost(Models.Entities.Ghost ghost)
        {
            if (CanGhostMove(ghost, ghost.CurrentDirection))
            {
                MoveGhost(ghost, ghost.CurrentDirection);
            }
            else
            {
                TryChangeGhostDirection(ghost);
            }
        }

        public bool CanGhostMove(Models.Entities.Ghost ghost, Entities.Direction direction)
        {
            if (_collisionDetector == null) return false;
            
            var (deltaX, deltaY) = GetMovementDelta(direction);
            double newX = ghost.X + deltaX;
            double newY = ghost.Y + deltaY;

            return _collisionDetector.CanMove(ghost, newX, newY);
        }

        public void MoveGhost(Models.Entities.Ghost ghost, Entities.Direction direction)
        {
            var (deltaX, deltaY) = GetMovementDelta(direction);
            ghost.X += deltaX;
            ghost.Y += deltaY;
        }

        public void TryChangeGhostDirection(Models.Entities.Ghost ghost)
        {
            var directions = new[] { Entities.Direction.Up, Entities.Direction.Down, Entities.Direction.Left, Entities.Direction.Right };
            var random = new Random();
            
            for (int i = 0; i < 4; i++)
            {
                var newDirection = directions[random.Next(directions.Length)];
                if (CanGhostMove(ghost, newDirection))
                {
                    ghost.CurrentDirection = newDirection;
                    break;
                }
            }
        }

        private (double deltaX, double deltaY) GetMovementDelta(Entities.Direction direction)
        {
            return direction switch
            {
                Entities.Direction.Up => (0, -GhostSpeed),
                Entities.Direction.Down => (0, GhostSpeed),
                Entities.Direction.Left => (-GhostSpeed, 0),
                Entities.Direction.Right => (GhostSpeed, 0),
                _ => (0, 0)
            };
        }
    }
}

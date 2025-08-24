using System;
using System.Collections.Generic;
using System.Linq;
using Capstone.Models.Entities;

namespace Capstone.Models.Services.Ghost
{
    public class GhostCollision : IGhostCollision
    {
        private ICollisionDetector? _collisionDetector;
        private readonly Dictionary<Models.Entities.Ghost, (double X, double Y)> _initialPositions = new();

        public void InitializeGhosts(IEnumerable<Models.Entities.Ghost> ghosts)
        {
            _initialPositions.Clear();
            
            // Guardar posiciones iniciales
            var ghostPositions = new[]
            {
                (Color: GhostColor.Red, X: 5 * 22, Y: 9 * 22),    // Blinky - Rojo 
                (Color: GhostColor.Blue, X: 5 * 22, Y: 20 * 22),   // Inky - Azul
                (Color: GhostColor.Pink, X: 7 * 22, Y: 20 * 22),   // Pinky - Rosa
                (Color: GhostColor.Orange, X: 7 * 22, Y: 9 * 22)   // Clyde - Naranja
            };

            foreach (var ghost in ghosts)
            {
                var position = ghostPositions.FirstOrDefault(p => p.Color == ghost.Color);
                if (position != default)
                {
                    _initialPositions[ghost] = (position.X, position.Y);
                }
            }
        }

        public void SetCollisionDetector(ICollisionDetector collisionDetector)
        {
            _collisionDetector = collisionDetector;
        }

        public bool CheckCollision(Models.Entities.Ghost ghost, Player player)
        {
            return _collisionDetector?.CheckEntityCollision(ghost, player) == true;
        }

        public void ResetGhostPosition(Models.Entities.Ghost ghost)
        {
            if (_initialPositions.TryGetValue(ghost, out var position))
            {
                ghost.X = position.X;
                ghost.Y = position.Y;
                ghost.CurrentDirection = Entities.Direction.Right;
                Console.WriteLine($"Fantasma {ghost.Color} reseteado a posicion inicial");
            }
        }
    }
}

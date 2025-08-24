using System;

namespace Capstone.Models.Services.Ghost
{
    public class GhostAI : IGhostAI
    {
        public void UpdateAI(Models.Entities.Ghost ghost)
        {
            var random = new Random();
            var directions = new[] { Entities.Direction.Up, Entities.Direction.Down, Entities.Direction.Left, Entities.Direction.Right };

            if (random.Next(0, 20) == 0)
            {
                var newDirection = directions[random.Next(directions.Length)];
                ghost.CurrentDirection = newDirection;
            }
        }
    }
}

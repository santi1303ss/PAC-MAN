using System;
using System.Collections.Generic;
using Capstone.Models.Entities;

namespace Capstone.Models.Services.Ghost
{
    public interface IGhostCollision
    {
        void InitializeGhosts(IEnumerable<Models.Entities.Ghost> ghosts);
        void SetCollisionDetector(ICollisionDetector collisionDetector);
        bool CheckCollision(Models.Entities.Ghost ghost, Player player);
        void ResetGhostPosition(Models.Entities.Ghost ghost);
    }
}

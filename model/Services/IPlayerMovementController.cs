using System;
using Capstone.Models.Entities;

namespace Capstone.Models.Services
{
    public interface IPlayerMovementController
    {
        bool IsMoving { get; }
        event Action? MovementStopped;
        event Action? MovementStarted;
        event Action? PlayerMoved;
        
        void StartMovement(Player player, Entities.Direction direction);
        void StopMovement();
        void UpdatePlayer();
        bool CanMoveInDirection(Player player, Entities.Direction direction);
    }
}

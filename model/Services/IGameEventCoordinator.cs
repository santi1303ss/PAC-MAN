using System;

namespace Capstone.Models.Services
{
    public interface IGameEventCoordinator
    {
        event Action<int>? ScoreUpdated;
        event Action<int>? LivesUpdated;
        event Action? GameOverOccurred;
        event Action? MapElementsChanged;
        event Action? GhostCollisionOccurred;
        
        void Initialize(IScoreManager scoreManager, ILifeManager lifeManager, IGhostManager ghostManager);
        void HandlePlayerMovement(Entities.Player player);
        void HandleGhostPlayerCollision(Models.Entities.Ghost ghost, Entities.Player player);
    }
}

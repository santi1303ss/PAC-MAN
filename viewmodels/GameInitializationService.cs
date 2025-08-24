using Capstone.Models.Entities;
using Capstone.Models.Services;

namespace Capstone.ViewModels
{
    public interface IGameInitializationService
    {
        Player InitializePlayer(IGameInitializer gameInitializer);
        void InitializeGhosts(IGameInitializer gameInitializer, IGhostManager ghostManager);
        void InitializeGameSystems(IGameInitializer gameInitializer);
        void InitializeEventCoordinator(IGameEventCoordinator gameEventCoordinator, IGhostManager ghostManager);
        void RestartGame(Player player, IGhostManager ghostManager, bool preserveScore = false);
    }

    public class GameInitializationService : IGameInitializationService
    {
        public Player InitializePlayer(IGameInitializer gameInitializer)
        {
            return gameInitializer.InitializePlayer(
                ServiceContainer.Instance.SpriteLoader,
                ServiceContainer.Instance.AnimationController);
        }

        public void InitializeGhosts(IGameInitializer gameInitializer, IGhostManager ghostManager)
        {
            gameInitializer.InitializeGhosts(
                ghostManager,
                ServiceContainer.Instance.SpriteLoader,
                ServiceContainer.Instance.MapData,
                ServiceContainer.Instance.CollisionDetector);
        }

        public void InitializeGameSystems(IGameInitializer gameInitializer)
        {
            gameInitializer.InitializeGame(ServiceContainer.Instance.LifeManager);
        }

        public void InitializeEventCoordinator(IGameEventCoordinator gameEventCoordinator, IGhostManager ghostManager)
        {
            gameEventCoordinator.Initialize(
                ServiceContainer.Instance.ScoreManager,
                ServiceContainer.Instance.LifeManager,
                ghostManager);
        }

        public void RestartGame(Player player, IGhostManager ghostManager, bool preserveScore = false)
        {
            player.X = 6 * 22;
            player.Y = 1 * 22;
            player.CurrentDirection = Direction.None;
            player.NextDirection = Direction.None;
            player.IsMoving = false;
            player.IsActive = true;

            if (!preserveScore)
            {
                ServiceContainer.Instance.ScoreManager.ResetScore();
            }
            ServiceContainer.Instance.LifeManager.ResetLives();

            ghostManager.ResetGhosts();

            ServiceContainer.Instance.MapData.ResetMap();
        }
    }
}

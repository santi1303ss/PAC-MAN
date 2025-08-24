using Capstone.Models.Entities;
using Capstone.Models.Map;

namespace Capstone.Models.Services
{
    public interface IGameInitializer
    {
        Player InitializePlayer(ISpriteLoader spriteLoader, IAnimationController animationController);
        void InitializeGhosts(IGhostManager ghostManager, ISpriteLoader spriteLoader, IMapData mapData, ICollisionDetector collisionDetector);
        void InitializeGame(ILifeManager lifeManager);
    }
}

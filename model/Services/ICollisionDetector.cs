using Capstone.Models.Entities;

namespace Capstone.Models.Services
{
    public interface ICollisionDetector
    {
        bool CanMove(IGameEntity entity, double newX, double newY);
        bool IsWalkable(double x, double y);
        bool CheckEntityCollision(IGameEntity entity1, IGameEntity entity2);
    }
}

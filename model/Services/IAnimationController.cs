using Capstone.Models.Entities;

namespace Capstone.Models.Services
{
    public interface IAnimationController
    {
        void StartAnimation(IGameEntity entity);
        void StopAnimation(IGameEntity entity);
        void UpdateAnimation(IGameEntity entity);
    }
}

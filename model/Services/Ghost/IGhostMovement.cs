namespace Capstone.Models.Services.Ghost
{
    public interface IGhostMovement
    {
        void Initialize(ICollisionDetector collisionDetector);
        void UpdateGhost(Models.Entities.Ghost ghost);
        bool CanGhostMove(Models.Entities.Ghost ghost, Entities.Direction direction);
        void MoveGhost(Models.Entities.Ghost ghost, Entities.Direction direction);
        void TryChangeGhostDirection(Models.Entities.Ghost ghost);
    }
}

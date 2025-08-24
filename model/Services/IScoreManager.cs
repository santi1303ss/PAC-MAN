using System;

namespace Capstone.Models.Services
{
    public interface IScoreManager
    {
        int CurrentScore { get; }
        event Action<int> ScoreChanged;
        event Action PowerPelletEaten;
        event Action VictoryAchieved;
        
        void AddPoints(int points);
        void ResetScore();
        bool CheckDotCollision(double playerX, double playerY, double playerSize);
        bool CheckVictoryCondition();
    }
}

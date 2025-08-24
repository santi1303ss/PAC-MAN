using System;

namespace Capstone.Models.Services
{
    public interface ILifeManager
    {
        int CurrentLives { get; }
        int MaxLives { get; }
        bool IsGameOver { get; }
        
        event Action<int>? LivesChanged;
        event Action? GameOver;
        
        void LoseLife();
        void ResetLives();
        void AddLife();
    }

    public class LifeManager : ILifeManager
    {
        private int _currentLives;
        private const int _maxLives = 3;

        public int CurrentLives 
        {
            get => _currentLives;
            private set
            {
                if (_currentLives != value)
                {
                    _currentLives = value;
                    LivesChanged?.Invoke(_currentLives);
                    
                    if (_currentLives <= 0)
                    {
                        GameOver?.Invoke();
                    }
                }
            }
        }

        public int MaxLives => _maxLives;
        public bool IsGameOver => CurrentLives <= 0;

        public event Action<int>? LivesChanged;
        public event Action? GameOver;
        public LifeManager()
        {
            ResetLives();
        }

        public void LoseLife()
        {
            if (CurrentLives > 0)
            {
                CurrentLives--;
            }
        }

        public void ResetLives()
        {
            CurrentLives = _maxLives;
        }

        private void CheckGameOver()
        {
            if (CurrentLives <= 0)
            {
                GameOver?.Invoke();
            }
        }

        public void AddLife()
        {
            if (CurrentLives < _maxLives)
            {
                CurrentLives++;
            }
        }
    }
}

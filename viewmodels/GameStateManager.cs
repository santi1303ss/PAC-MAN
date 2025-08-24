using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia.Controls.Shapes;
using Capstone.Models.Entities;
using Capstone.Models.Services;
using Capstone.Models.Rendering;

namespace Capstone.ViewModels
{
    public interface IGameStateManager
    {
        event Action<int>? ScoreChanged;
        event Action<int>? LivesChanged;
        event Action? MapElementsChanged;
        
        int Score { get; }
        int Lives { get; }
        ObservableCollection<int> LivesCollection { get; }
        List<Rectangle> WallElements { get; }
        List<Ellipse> DotElements { get; }
        List<Avalonia.Controls.Image> CherryElements { get; }
        List<Avalonia.Controls.Image> PowerFoodElements { get; }
        List<Ghost> Ghosts { get; }
        
        void Initialize(IGameEventCoordinator gameEventCoordinator);
        void UpdateMapElements(IMapRenderer mapRenderer);
        void UpdateGhostsCollection(IGhostManager ghostManager);
    }

    public class GameStateManager : IGameStateManager
    {
        private int _score;
        private int _lives;
        private ObservableCollection<int> _livesCollection = new();
        private List<Rectangle> _wallElements = new();
        private List<Ellipse> _dotElements = new();
        private List<Avalonia.Controls.Image> _cherryElements = new();
        private List<Avalonia.Controls.Image> _powerFoodElements = new();
        private List<Ghost> _ghosts = new();

        public event Action<int>? ScoreChanged;
        public event Action<int>? LivesChanged;
        public event Action? MapElementsChanged;

        public int Score => _score;
        public int Lives => _lives;
        public ObservableCollection<int> LivesCollection => _livesCollection;
        public List<Rectangle> WallElements => _wallElements;
        public List<Ellipse> DotElements => _dotElements;
        public List<Avalonia.Controls.Image> CherryElements => _cherryElements;
        public List<Avalonia.Controls.Image> PowerFoodElements => _powerFoodElements;
        public List<Ghost> Ghosts => _ghosts;

        public void Initialize(IGameEventCoordinator gameEventCoordinator)
        {
            gameEventCoordinator.ScoreUpdated += OnScoreChanged;
            gameEventCoordinator.LivesUpdated += OnLivesChanged;
            gameEventCoordinator.MapElementsChanged += OnMapElementsChanged;

            _lives = ServiceContainer.Instance.LifeManager.CurrentLives;
            _score = 0;
            UpdateLivesCollection();
        }

        public void UpdateMapElements(IMapRenderer mapRenderer)
        {
            _wallElements = mapRenderer.RenderWalls();
            _dotElements = mapRenderer.RenderDots();
            _cherryElements = mapRenderer.RenderCherries();
            _powerFoodElements = mapRenderer.RenderPowerFoods();
        }

        public void UpdateGhostsCollection(IGhostManager ghostManager)
        {
            var ghostList = new List<Ghost>();
            foreach (var ghost in ghostManager.Ghosts)
            {
                ghostList.Add(ghost);
            }
            _ghosts = ghostList;
        }

        private void UpdateLivesCollection()
        {
            _livesCollection.Clear();
            for (int i = 0; i < _lives; i++)
            {
                _livesCollection.Add(i);
            }
        }

        private void OnScoreChanged(int newScore)
        {
            _score = newScore;
            ScoreChanged?.Invoke(newScore);
        }

        private void OnLivesChanged(int newLives)
        {
            _lives = newLives;
            UpdateLivesCollection();
            LivesChanged?.Invoke(newLives);
        }

        private void OnMapElementsChanged()
        {
            MapElementsChanged?.Invoke();
        }
    }
}

using System;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Capstone.Views
{
    public partial class GameOverControl : UserControl
    {
        public event Action? PlayAgainRequested;
        public event Action? MenuRequested;

        public GameOverControl()
        {
            InitializeComponent();
            
            var playAgainButton = this.FindControl<Button>("PlayAgainButton");
            var menuButton = this.FindControl<Button>("MenuButton");
            
            if (playAgainButton != null)
                playAgainButton.Click += OnPlayAgainClick;
            
            if (menuButton != null)
                menuButton.Click += OnMenuClick;
        }

        public void SetGameOverState(bool isVictory, int finalScore)
        {
            var titleText = this.FindControl<TextBlock>("TitleText");
            var scoreText = this.FindControl<TextBlock>("FinalScoreText");
            
            if (titleText != null)
            {
                titleText.Text = isVictory ? "VICTORIA" : "GAME OVER";
                titleText.Foreground = isVictory ? 
                    Avalonia.Media.Brushes.Gold : 
                    Avalonia.Media.Brushes.Red;
            }
            
            if (scoreText != null)
            {
                scoreText.Text = $"Puntuación Final: {finalScore}";
            }
        }

        private void OnPlayAgainClick(object? sender, RoutedEventArgs e)
        {
            PlayAgainRequested?.Invoke();
        }

        private void OnMenuClick(object? sender, RoutedEventArgs e)
        {
            MenuRequested?.Invoke();
        }
    }
}

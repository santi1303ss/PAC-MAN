using Avalonia.Controls;
using Capstone.Views.View;

namespace Capstone;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        MainContent.Content = new StartMenuControl(this);
    }

    public void ShowStartMenu()
    {
        MainContent.Content = new StartMenuControl(this);
    }

    public void ShowGameBoard()
    {
        // Reiniciar completamente el juego
        ResetGame();
        MainContent.Content = new GameBoardControl();
    }

    private void ResetGame()
    {
        // Reiniciar todos los servicios del juego
        Capstone.Models.Services.ServiceContainer.Instance.Reset();
    }

    public void ShowScoreBoard()
    {
        MainContent.Content = new ScoreBoardControl();
    }

    public void ExitApp()
    {
        this.Close();
    }
}

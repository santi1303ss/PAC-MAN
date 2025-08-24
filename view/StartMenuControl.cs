using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Capstone.ViewModels;

namespace Capstone.Views.View;

public partial class StartMenuControl : UserControl
{
    public StartMenuControl(MainWindow mainWindow)
    {
        AvaloniaXamlLoader.Load(this);
        var vm = new StartMenuViewModel();
        this.DataContext = vm;
        vm.StartGameRequested += () => mainWindow.ShowGameBoard();
        vm.ShowScoreBoardRequested += () => mainWindow.ShowScoreBoard();
        vm.ExitRequested += () => mainWindow.ExitApp();
    }

    public StartMenuControl() { }
}

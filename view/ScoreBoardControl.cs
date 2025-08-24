using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Capstone.ViewModels;

namespace Capstone.Views.View;

public partial class ScoreBoardControl : UserControl
{
    public ScoreBoardControl()
    {
        AvaloniaXamlLoader.Load(this);
        var vm = new ScoreBoardViewModel();
        this.DataContext = vm;
        vm.GoHomeRequested += () =>
        {
            if (this.VisualRoot is MainWindow mainWindow)
                mainWindow.ShowStartMenu();
        };
    }
}

using System;
using System.Windows.Input;

namespace Capstone.ViewModels;

public class StartMenuViewModel
{
    public ICommand StartGameCommand { get; }
    public ICommand ShowScoreBoardCommand { get; }
    public ICommand ExitCommand { get; }

    public event Action? StartGameRequested;
    public event Action? ShowScoreBoardRequested;
    public event Action? ExitRequested;

    public StartMenuViewModel()
    {
        StartGameCommand = new RelayCommand(_ => StartGameRequested?.Invoke());
        ShowScoreBoardCommand = new RelayCommand(_ => ShowScoreBoardRequested?.Invoke());
        ExitCommand = new RelayCommand(_ => ExitRequested?.Invoke());
    }
}

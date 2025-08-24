using System;
using System.Windows.Input;

namespace Capstone.ViewModels;

public class ScoreBoardViewModel
{
    public ICommand GoHomeCommand { get; }
    public event Action? GoHomeRequested;

    public ScoreBoardViewModel()
    {
        GoHomeCommand = new RelayCommand(_ => GoHomeRequested?.Invoke());
    }
}

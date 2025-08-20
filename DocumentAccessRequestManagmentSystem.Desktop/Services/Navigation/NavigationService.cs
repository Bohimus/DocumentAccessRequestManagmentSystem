using DocumentAccessRequestManagmentSystem.Desktop.ViewModels;
using System.ComponentModel;

namespace DocumentAccessRequestManagmentSystem.Desktop.Services.Navigation;

public class NavigationService() : INotifyPropertyChanged
{
    private object? _currentViewModel;

    public object? CurrentViewModel
    {
        get => _currentViewModel;
        set
        {
            if (_currentViewModel != value)
            {
                _currentViewModel = value;
                OnPropertyChanged(nameof(CurrentViewModel));
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string name) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    public async Task NavigateAsync<TViewModel>(TViewModel viewModel) where TViewModel : AsyncViewModel
    {
        CurrentViewModel = viewModel;
        await viewModel.LoadAsync();
    }
}

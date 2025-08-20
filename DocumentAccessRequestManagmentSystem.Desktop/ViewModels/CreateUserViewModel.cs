namespace DocumentAccessRequestManagmentSystem.Desktop.ViewModels;

using DocumentAccessRequestManagmentSystem.Desktop.Commands;
using DocumentAccessRequestManagmentSystem.Desktop.Models;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

public class CreateUserViewModel : INotifyPropertyChanged
{
    public CreateUserModel User { get; } = new();

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public string Username
    {
        get => User.Username;
        set
        {
            if (User.Username == value)
            {
                return;
            }

            User.Username = value;
            OnPropertyChanged(nameof(Username));
        }
    }

    public CreateUserViewModel()
    {
        SaveCommand = new RelayCommand(_ => OnSave());
        CancelCommand = new RelayCommand(_ => OnCancel());
    }

    private void OnSave()
    {
        CloseWindow(true);
    }

    private void OnCancel()
    {
        CloseWindow(true);
    }

    private void CloseWindow(bool dialogResult)
    {
        foreach (Window window in Application.Current.Windows)
        {
            if (window.DataContext == this)
            {
                window.DialogResult = dialogResult;
                window.Close();
                break;
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string name) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

using DocumentAccessRequestManagmentSystem.Desktop.Commands;
using DocumentAccessRequestManagmentSystem.Desktop.Models;
using DocumentAccessRequestManagmentSystem.Desktop.Services.Api;
using DocumentAccessRequestManagmentSystem.Desktop.Views;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

using WpfApplication = System.Windows.Application;

namespace DocumentAccessRequestManagmentSystem.Desktop.ViewModels;

public class UsersViewModel : AsyncViewModel, INotifyPropertyChanged
{
    private readonly UserService _userService;

    public ICommand AddNewUserCommand { get; }

    public ObservableCollection<ReadUserModel> Users { get; } = [];

    public UsersViewModel(UserService userService)
    {
        _userService = userService;

        AddNewUserCommand = new AsyncRelayCommand(async (_) => await CreateUser());
    }

    private bool _isLoading;

    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            if (_isLoading == value)
            {
                return;
            }

            _isLoading = value;
            OnPropertyChanged(nameof(IsLoading));
        }
    }

    public override async Task LoadAsync()
    {
        IsLoading = true;

        var users = await _userService.GetUsersAsync();

        Users.Clear();

        foreach (var user in users)
        {
            Users.Add(user);
        }

        IsLoading = false;
    }

    private async Task CreateUser()
    {
        var vm = new CreateUserViewModel();

        var window = new CreateUserWindow
        {
            DataContext = vm,
            Owner = WpfApplication.Current.MainWindow
        };

        bool? dialogResult = window.ShowDialog();

        if (dialogResult == true)
        {
            var requestResult = await _userService.CreateUserAsync(vm.User);

            if (!requestResult)
            {
                ShowErrorMessageBox();
            }

            await LoadAsync();
        }
    }

    private static void ShowErrorMessageBox()
    {
        var messageBoxText = "Username is taken or empty!";
        var caption = "Failed Operation";
        var button = MessageBoxButton.OK;
        var icon = MessageBoxImage.Error;
        var res = MessageBoxResult.None;
        _ = MessageBox.Show(messageBoxText, caption, button, icon, res);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string name) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

}

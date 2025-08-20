namespace DocumentAccessRequestManagmentSystem.Desktop.ViewModels;

using DocumentAccessRequestManagmentSystem.Desktop.Commands;
using DocumentAccessRequestManagmentSystem.Desktop.Services.Api;
using DocumentAccessRequestManagmentSystem.Desktop.Services.Navigation;
using System.Windows.Input;

public class MainViewModel
{
    private readonly UserService _userService;

    public NavigationService NavigationService { get; }

    public ICommand NavigateMenuCommand { get; }
    public ICommand NavigateUsersCommand { get; }

    public MainViewModel(NavigationService navigationService, UserService userService)
    {
        NavigationService = navigationService;
        _userService = userService;

        _ = NavigationService.NavigateAsync<MenuViewModel>(new MenuViewModel());


        NavigateMenuCommand = new AsyncRelayCommand(async _ =>
            await NavigationService.NavigateAsync<MenuViewModel>(new MenuViewModel()));

        NavigateUsersCommand = new AsyncRelayCommand(async _ =>
            await NavigationService.NavigateAsync<UsersViewModel>(new UsersViewModel(_userService)));
    }
}

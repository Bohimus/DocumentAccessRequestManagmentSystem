using DocumentAccessRequestManagmentSystem.Desktop.Services.Api;
using DocumentAccessRequestManagmentSystem.Desktop.Services.Navigation;
using DocumentAccessRequestManagmentSystem.Desktop.ViewModels;
using DocumentAccessRequestManagmentSystem.Desktop.Views;
using System.Net.Http;
using System.Windows;

using WpfApplication = System.Windows.Application;

namespace DocumentAccessRequestManagmentSystem.Desktop;

public partial class App : WpfApplication
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var navigationService = new NavigationService();

        var httpClient = new HttpClient { BaseAddress = new Uri("https://localhost:7023/") };
        var apiClient = new ApiClient(httpClient);
        var userService = new UserService(apiClient);

        var mainViewModel = new MainViewModel(navigationService, userService);
        var mainWindow = new MainWindow { DataContext = mainViewModel };
        mainWindow.Show();
    }
}

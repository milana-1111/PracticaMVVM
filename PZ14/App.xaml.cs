using System.Windows;
using HomeLibrary.Services;
using HomeLibrary.ViewModels;
using HomeLibrary.Views;
using Microsoft.Extensions.DependencyInjection;

namespace HomeLibrary;

/// <summary>
/// Класс приложения. Здесь - единая точка регистрации сервисов и запуск главного окна.
/// </summary>
public partial class App : Application
{
    private ServiceProvider? _serviceProvider;

    /// <summary>
    /// Собирает контейнер сервисов, открывает первый экран и показывает главное окно.
    /// </summary>
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        ServiceCollection services = new ServiceCollection();
        ConfigureServices(services);
        _serviceProvider = services.BuildServiceProvider();

        // первый экран - список книг
        INavigationService navigation = _serviceProvider.GetRequiredService<INavigationService>();
        navigation.NavigateTo<BookListViewModel>();

        MainWindow window = _serviceProvider.GetRequiredService<MainWindow>();
        window.Show();
    }

    /// <summary>
    /// Единая точка регистрации: здесь описано, какие сервисы и ViewModel есть в приложении.
    /// </summary>
    private static void ConfigureServices(IServiceCollection services)
    {
        // сервисы (в одном экземпляре на всё приложение)
        services.AddSingleton<IBookRepository, InMemoryBookRepository>();
        services.AddSingleton<IDialogService, WpfDialogService>();
        services.AddSingleton<INavigationService, NavigationService>();

        // ViewModel
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<BookListViewModel>();   // один экземпляр: список подписан на коллекцию книг
        services.AddTransient<BookEditViewModel>();   // новый экземпляр на каждое открытие формы

        // окно
        services.AddSingleton<MainWindow>();
    }
}

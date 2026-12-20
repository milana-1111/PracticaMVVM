using HomeLibrary.Services;
using HomeLibrary.ViewModels;
using HomeLibrary.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PZ14.Data;
using PZ14.Services;
using System.Windows;

namespace HomeLibrary;

public partial class App : Application
{
    private ServiceProvider? _serviceProvider;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        ServiceCollection services = new ServiceCollection();
        ConfigureServices(services);
        _serviceProvider = services.BuildServiceProvider();

        try
        {
            // применяем миграции и загружаем книги из базы
            await _serviceProvider.GetRequiredService<IBookRepository>().LoadAsync();
        }
        catch (Exception ex)
        {
            _serviceProvider.GetRequiredService<IDialogService>().ShowError(
                "Не удалось подключиться к базе данных.\n" +
                "Проверьте, что SQL Server запущен, строка подключения в Data/DatabaseSettings.cs верна " +
                "и миграция создана (Add-Migration).\n\n" + ex.Message,
                "Ошибка базы данных");
            Shutdown();
            return;
        }

        INavigationService navigation = _serviceProvider.GetRequiredService<INavigationService>();
        navigation.NavigateTo<BookListViewModel>();

        MainWindow window = _serviceProvider.GetRequiredService<MainWindow>();
        window.Show();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        // НОВОЕ: фабрика контекстов EF Core
        services.AddDbContextFactory<AppDbContext>(options =>
            options.UseSqlServer(DatabaseSettings.ConnectionString));

        // ИЗМЕНЕНО: вместо InMemoryBookRepository - EfBookRepository
        services.AddSingleton<IBookRepository, EfBookRepository>();
        services.AddSingleton<IDialogService, WpfDialogService>();
        services.AddSingleton<INavigationService, NavigationService>();

        services.AddSingleton<MainViewModel>();
        services.AddSingleton<BookListViewModel>();
        services.AddTransient<BookEditViewModel>();

        services.AddSingleton<MainWindow>();
    }
}
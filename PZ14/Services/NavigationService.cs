using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;

namespace HomeLibrary.Services;

/// <summary>
/// Реализация навигации. ViewModel экранов запрашиваются у контейнера сервисов, а не создаются через new, переключение экранов
/// </summary>
public partial class NavigationService : ObservableObject, INavigationService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly Stack<ObservableObject> _backStack = new Stack<ObservableObject>();

    [ObservableProperty]
    private ObservableObject? _currentViewModel;

    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }
    public bool CanGoBack => _backStack.Count > 0;
    public void NavigateTo<TViewModel>(Action<TViewModel>? initialize = null, bool resetHistory = false)
        where TViewModel : ObservableObject
    {
        TViewModel viewModel = _serviceProvider.GetRequiredService<TViewModel>();
        initialize?.Invoke(viewModel);

        if (resetHistory)
            _backStack.Clear();
        else if (CurrentViewModel != null && !ReferenceEquals(CurrentViewModel, viewModel))
            _backStack.Push(CurrentViewModel);

        CurrentViewModel = viewModel;
        OnPropertyChanged(nameof(CanGoBack));
    }
    public bool GoBack()
    {
        if (!CanGoBack)
            return false;

        CurrentViewModel = _backStack.Pop();
        OnPropertyChanged(nameof(CanGoBack));
        return true;
    }
}

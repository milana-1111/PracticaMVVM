using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HomeLibrary.Services;

namespace HomeLibrary.ViewModels;

/// <summary>
/// ViewModel главного окна-оболочки: меню навигации и текущий экран.
/// </summary>
public partial class MainViewModel : ObservableObject
{
    private readonly INavigationService _navigation;

    public MainViewModel(INavigationService navigation)
    {
        _navigation = navigation;
        _navigation.PropertyChanged += OnNavigationChanged;
    }

    public ObservableObject? CurrentViewModel => _navigation.CurrentViewModel;

    [RelayCommand(CanExecute = nameof(CanGoBack))]
    private void GoBack()
    {
        _navigation.GoBack();
    }

    private bool CanGoBack()
    {
        return _navigation.CanGoBack;
    }

    [RelayCommand]
    private void ShowBooks()
    {
        _navigation.NavigateTo<BookListViewModel>(resetHistory: true);
    }

    [RelayCommand]
    private void AddBook()
    {
        _navigation.NavigateTo<BookEditViewModel>(viewModel => viewModel.Initialize(null));
    }

    private void OnNavigationChanged(object? sender, PropertyChangedEventArgs e)
    {
        OnPropertyChanged(nameof(CurrentViewModel));
        GoBackCommand.NotifyCanExecuteChanged();
    }
}

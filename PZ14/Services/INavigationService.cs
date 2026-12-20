using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace HomeLibrary.Services;

/// <summary>
/// Навигация между экранами: хранит текущую ViewModel и историю переходов, переключение экранов
/// </summary>
public interface INavigationService : INotifyPropertyChanged
{
    ObservableObject? CurrentViewModel { get; }

    bool CanGoBack { get; }

    void NavigateTo<TViewModel>(Action<TViewModel>? initialize = null, bool resetHistory = false)
        where TViewModel : ObservableObject;

    bool GoBack();
}

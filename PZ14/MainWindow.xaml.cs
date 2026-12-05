using System.Windows;
using HomeLibrary.ViewModels;

namespace HomeLibrary.Views;

/// <summary>
/// Главное окно-оболочка. ViewModel приходит из контейнера сервисов, new нигде не используется
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}

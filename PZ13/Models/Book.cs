using CommunityToolkit.Mvvm.ComponentModel;

namespace HomeLibrary.Models;

/// <summary>
/// Книга домашней библиотеки. Свойства уведомляют интерфейс об изменениях
/// </summary>
public partial class Book : ObservableObject
{
    /// <summary>Идентификатор </summary>
    public int Id { get; set; }

    [ObservableProperty]
    private string _title = "";

    [ObservableProperty]
    private string _author = "";

    [ObservableProperty]
    private int _year;

    [ObservableProperty]
    private int _pages;

    [ObservableProperty]
    private bool _isRead;
}

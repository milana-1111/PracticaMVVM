using CommunityToolkit.Mvvm.ComponentModel;

namespace HomeLibrary.Models;

/// <summary>
/// Книга домашней библиотеки. Свойства уведомляют интерфейс об изменениях
/// </summary>
public partial class Book : ObservableObject
{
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

    public Book Copy()
    {
        return new Book
        {
            Id = Id,
            Title = Title,
            Author = Author,
            Year = Year,
            Pages = Pages,
            IsRead = IsRead
        };
    }

    public void ApplyFrom(Book other)
    {
        Title = other.Title;
        Author = other.Author;
        Year = other.Year;
        Pages = other.Pages;
        IsRead = other.IsRead;
    }
}

using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HomeLibrary.Models;
using HomeLibrary.Services;

namespace HomeLibrary.ViewModels;

/// <summary>
/// ViewModel главного окна: список книг, форма добавления и итоговые показатели
/// </summary>
public partial class MainViewModel : ObservableObject
{
    private const int MinYear = 1000;

    private readonly SampleDataService _dataService = new SampleDataService();

    /// <summary>Загружает тестовые данные и подписывается на изменения спискат</summary>
    public MainViewModel()
    {
        Books.CollectionChanged += OnBooksCollectionChanged;

        foreach (Book book in _dataService.GetBooks())
            Books.Add(book);
    }

    /// <summary>Список книг /summary>
    public ObservableCollection<Book> Books { get; } = new ObservableCollection<Book>();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RemoveBookCommand))]
    [NotifyCanExecuteChangedFor(nameof(ToggleReadCommand))]
    private Book? _selectedBook;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FormError))]
    [NotifyCanExecuteChangedFor(nameof(AddBookCommand))]
    private string _newTitle = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FormError))]
    [NotifyCanExecuteChangedFor(nameof(AddBookCommand))]
    private string _newAuthor = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FormError))]
    [NotifyCanExecuteChangedFor(nameof(AddBookCommand))]
    private string _newYear = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FormError))]
    [NotifyCanExecuteChangedFor(nameof(AddBookCommand))]
    private string _newPages = "";

    [ObservableProperty]
    private bool _newIsRead;

    public int TotalBooks => Books.Count;
    public int ReadPages => Books.Where(book => book.IsRead).Sum(book => book.Pages);

    public string FormError => ValidateForm() ?? "";

    [RelayCommand(CanExecute = nameof(CanAddBook))]
    private void AddBook()
    {
        int year = int.Parse(NewYear);
        int pages = int.Parse(NewPages);

        Books.Add(new Book
        {
            Id = Books.Count == 0 ? 1 : Books.Max(book => book.Id) + 1,
            Title = NewTitle.Trim(),
            Author = NewAuthor.Trim(),
            Year = year,
            Pages = pages,
            IsRead = NewIsRead
        });

        ResetForm();
    }

    private bool CanAddBook()
    {
        return ValidateForm() == null;
    }

    [RelayCommand]
    private void ResetForm()
    {
        NewTitle = "";
        NewAuthor = "";
        NewYear = "";
        NewPages = "";
        NewIsRead = false;
    }

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private void RemoveBook()
    {
        if (SelectedBook != null)
            Books.Remove(SelectedBook);
    }

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private void ToggleRead()
    {
        if (SelectedBook != null)
            SelectedBook.IsRead = !SelectedBook.IsRead;
    }

    private bool HasSelection()
    {
        return SelectedBook != null;
    }


    private string? ValidateForm()
    {
        if (string.IsNullOrWhiteSpace(NewTitle))
            return "Введите название книги";

        if (string.IsNullOrWhiteSpace(NewAuthor))
            return "Введите автора";

        if (!int.TryParse(NewYear, out int year) || year < MinYear || year > DateTime.Now.Year)
            return $"Год издания: число от {MinYear} до {DateTime.Now.Year}";

        if (!int.TryParse(NewPages, out int pages) || pages <= 0)
            return "Количество страниц: целое число больше 0";

        return null;
    }

    private void OnBooksCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.OldItems != null)
        {
            foreach (Book book in e.OldItems)
                book.PropertyChanged -= OnBookPropertyChanged;
        }

        if (e.NewItems != null)
        {
            foreach (Book book in e.NewItems)
                book.PropertyChanged += OnBookPropertyChanged;
        }

        UpdateTotals();
    }

    private void OnBookPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        UpdateTotals();
    }

    private void UpdateTotals()
    {
        OnPropertyChanged(nameof(TotalBooks));
        OnPropertyChanged(nameof(ReadPages));
    }
}

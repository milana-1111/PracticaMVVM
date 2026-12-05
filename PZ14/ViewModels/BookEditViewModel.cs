using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HomeLibrary.Models;
using HomeLibrary.Services;

namespace HomeLibrary.ViewModels;

/// <summary>
/// Универсальная ViewModel формы книги: создание новой записи и редактирование существующей
/// </summary>
public partial class BookEditViewModel : ObservableObject
{
    private const int MinYear = 1000;

    private readonly IBookRepository _repository;
    private readonly INavigationService _navigation;
    private readonly IDialogService _dialogService;

    private Book? _editingBook;   

    public BookEditViewModel(IBookRepository repository, INavigationService navigation, IDialogService dialogService)
    {
        _repository = repository;
        _navigation = navigation;
        _dialogService = dialogService;
    }

    [ObservableProperty]
    private string _screenTitle = "Новая книга";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FormError))]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _title = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FormError))]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _author = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FormError))]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _yearText = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FormError))]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _pagesText = "";

    [ObservableProperty]
    private bool _isRead;

    public string FormError => ValidateForm() ?? "";

    public void Initialize(Book? book)
    {
        _editingBook = book;

        if (book == null)
        {
            ScreenTitle = "Новая книга";
            Title = "";
            Author = "";
            YearText = "";
            PagesText = "";
            IsRead = false;
        }
        else
        {
            ScreenTitle = "Редактирование книги";
            Title = book.Title;
            Author = book.Author;
            YearText = book.Year.ToString();
            PagesText = book.Pages.ToString();
            IsRead = book.IsRead;
        }
    }

    [RelayCommand(CanExecute = nameof(CanSave))]
    private void Save()
    {
        string? error = ValidateForm();
        if (error != null)
        {
            _dialogService.ShowError(error, "Ошибка ввода");
            return;
        }

        int year = int.Parse(YearText);
        int pages = int.Parse(PagesText);

        if (_editingBook == null)
        {
            _repository.Add(new Book
            {
                Title = Title.Trim(),
                Author = Author.Trim(),
                Year = year,
                Pages = pages,
                IsRead = IsRead
            });
        }
        else
        {
            _editingBook.Title = Title.Trim();
            _editingBook.Author = Author.Trim();
            _editingBook.Year = year;
            _editingBook.Pages = pages;
            _editingBook.IsRead = IsRead;
            _repository.Update(_editingBook);
        }

        _navigation.GoBack();
    }

    private bool CanSave()
    {
        return ValidateForm() == null;
    }

    [RelayCommand]
    private void Back()
    {
        _navigation.GoBack();
    }

    private string? ValidateForm()
    {
        if (string.IsNullOrWhiteSpace(Title))
            return "Введите название книги";

        if (string.IsNullOrWhiteSpace(Author))
            return "Введите автора";

        if (!int.TryParse(YearText, out int year) || year < MinYear || year > DateTime.Now.Year)
            return $"Год издания: число от {MinYear} до {DateTime.Now.Year}";

        if (!int.TryParse(PagesText, out int pages) || pages <= 0)
            return "Количество страниц: целое число больше 0";

        return null;
    }
}

using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HomeLibrary.Models;
using HomeLibrary.Services;

namespace HomeLibrary.ViewModels;

/// <summary>
/// ViewModel главного экрана: список книг, показатели и переходы к добавлению, редактированию, удалени
/// </summary>
public partial class BookListViewModel : ObservableObject
{
    private readonly IBookRepository _repository;
    private readonly INavigationService _navigation;
    private readonly IDialogService _dialogService;

    public BookListViewModel(IBookRepository repository, INavigationService navigation, IDialogService dialogService)
    {
        _repository = repository;
        _navigation = navigation;
        _dialogService = dialogService;

        Books = _repository.Books;
        Books.CollectionChanged += OnBooksCollectionChanged;

        foreach (Book book in Books)
            book.PropertyChanged += OnBookPropertyChanged;
    }

    public ObservableCollection<Book> Books { get; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EditBookCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteBookCommand))]
    [NotifyCanExecuteChangedFor(nameof(ToggleReadCommand))]
    private Book? _selectedBook;

    public int TotalBooks => Books.Count;

    public int ReadPages => Books.Where(book => book.IsRead).Sum(book => book.Pages);

    [RelayCommand]
    private void AddBook()
    {
        _navigation.NavigateTo<BookEditViewModel>(viewModel => viewModel.Initialize(null));
    }

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private void EditBook()
    {
        Book? book = SelectedBook;
        if (book == null)
            return;

        _navigation.NavigateTo<BookEditViewModel>(viewModel => viewModel.Initialize(book));
    }

    [RelayCommand(CanExecute = nameof(HasSelection))]
   
    private async Task DeleteBook()
    {
        Book? book = SelectedBook;
        if (book == null)
            return;

        if (!_dialogService.Confirm($"Удалить книгу «{book.Title}»?", "Удаление"))
            return;

        try
        {
            await _repository.RemoveAsync(book);
        }
        catch (Exception ex)
        {
            _dialogService.ShowError("Не удалось удалить книгу: " + ex.Message, "Ошибка базы данных");
        }
    }

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private async Task ToggleRead()
    {
        Book? book = SelectedBook;
        if (book == null)
            return;

        Book updated = book.Copy();
        updated.IsRead = !book.IsRead;

        try
        {
            await _repository.UpdateAsync(updated);
        }
        catch (Exception ex)
        {
            _dialogService.ShowError("Не удалось сохранить изменение: " + ex.Message, "Ошибка базы данных");
        }
    }

    private bool HasSelection()
    {
        return SelectedBook != null;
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

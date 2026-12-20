using System.Collections.ObjectModel;
using HomeLibrary.Models;
using System.Collections.ObjectModel;
using HomeLibrary.Models;

//интерфейс и реализация с книгами

namespace HomeLibrary.Services;

public interface IBookRepository
{
    ObservableCollection<Book> Books { get; }

    Task LoadAsync();
    Task AddAsync(Book book);
    Task RemoveAsync(Book book);
    Task UpdateAsync(Book book);
}

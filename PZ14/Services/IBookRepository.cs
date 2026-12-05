using System.Collections.ObjectModel;
using HomeLibrary.Models;

namespace HomeLibrary.Services;

/// <summary>
/// Общий источник данных: список книг и операции над ним. Экраны работают с одним и тем же состоянием
/// </summary>
public interface IBookRepository
{
    ObservableCollection<Book> Books { get; }

    void Add(Book book);

    void Remove(Book book);

    void Update(Book book);
}

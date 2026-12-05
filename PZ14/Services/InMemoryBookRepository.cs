using System.Collections.ObjectModel;
using HomeLibrary.Models;

namespace HomeLibrary.Services;

/// <summary>
/// Хранилище книг в памяти. Начальные данные - тестовые
/// </summary>
public class InMemoryBookRepository : IBookRepository
{
    public InMemoryBookRepository()
    {
        Books = new ObservableCollection<Book>
        {
            new Book { Id = 1, Title = "Мастер и Маргарита", Author = "М. Булгаков", Year = 1967, Pages = 480, IsRead = true },
            new Book { Id = 2, Title = "Преступление и наказание", Author = "Ф. Достоевский", Year = 1866, Pages = 592, IsRead = true },
            new Book { Id = 3, Title = "1984", Author = "Дж. Оруэлл", Year = 1949, Pages = 328, IsRead = false },
            new Book { Id = 4, Title = "Чистый код", Author = "Р. Мартин", Year = 2008, Pages = 464, IsRead = false },
            new Book { Id = 5, Title = "Маленький принц", Author = "А. де Сент-Экзюпери", Year = 1943, Pages = 96, IsRead = true },
            new Book { Id = 6, Title = "Жизнь Миланы", Author = "М. Джумабаева", Year = 2026, Pages = 67, IsRead = true}
        };
    }

    public ObservableCollection<Book> Books { get; }

    public void Add(Book book)
    {
        book.Id = Books.Count == 0 ? 1 : Books.Max(item => item.Id) + 1;
        Books.Add(book);
    }

    public void Remove(Book book)
    {
        Books.Remove(book);
    }

    public void Update(Book book)
    {

    }
}

using HomeLibrary.Models;
using HomeLibrary.Services;
using Microsoft.EntityFrameworkCore;
using PZ14.Data;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//интерфейс и реализация с книгами

namespace PZ14.Services
{
    public class EfBookRepository : IBookRepository
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;

        public EfBookRepository(IDbContextFactory<AppDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public ObservableCollection<Book> Books { get; } = new ObservableCollection<Book>();

        public async Task LoadAsync()
        {
            await using AppDbContext db = await _contextFactory.CreateDbContextAsync();

            await DbInitializer.InitializeAsync(db);

            List<Book> books = await db.Books.AsNoTracking().OrderBy(book => book.Id).ToListAsync();

            Books.Clear();
            foreach (Book book in books)
                Books.Add(book);
        }

        public async Task AddAsync(Book book)
        {
            await using AppDbContext db = await _contextFactory.CreateDbContextAsync();

            db.Books.Add(book);
            await db.SaveChangesAsync();   // после сохранения у книги появляется Id

            Books.Add(book);
        }

        public async Task RemoveAsync(Book book)
        {
            await using AppDbContext db = await _contextFactory.CreateDbContextAsync();

            db.Books.Remove(book);
            await db.SaveChangesAsync();

            Books.Remove(book);
        }

        public async Task UpdateAsync(Book book)
        {
            await using AppDbContext db = await _contextFactory.CreateDbContextAsync();

            db.Books.Update(book);
            await db.SaveChangesAsync();

            // объект на экране обновляем только после успешного сохранения
            Book? existing = Books.FirstOrDefault(item => item.Id == book.Id);
            if (existing != null && !ReferenceEquals(existing, book))
                existing.ApplyFrom(book);
        }
    }
}

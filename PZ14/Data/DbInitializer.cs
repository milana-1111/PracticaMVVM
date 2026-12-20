using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HomeLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace PZ14.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(AppDbContext db)
        {
            await db.Database.MigrateAsync();

            if (await db.Books.AnyAsync())
                return;

            db.Books.AddRange(
                new Book { Title = "Мастер и Маргарита", Author = "М. Булгаков", Year = 1967, Pages = 480, IsRead = true },
                new Book { Title = "Преступление и наказание", Author = "Ф. Достоевский", Year = 1866, Pages = 592, IsRead = true },
                new Book { Title = "1984", Author = "Дж. Оруэлл", Year = 1949, Pages = 328, IsRead = false },
                new Book { Title = "Чистый код", Author = "Р. Мартин", Year = 2008, Pages = 464, IsRead = false },
                new Book { Title = "Маленький принц", Author = "А. де Сент-Экзюпери", Year = 1943, Pages = 96, IsRead = true });

            await db.SaveChangesAsync();
        }
    }
}

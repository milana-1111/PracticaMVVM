using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HomeLibrary.Models;

namespace HomeLibrary.Tests
{
    public class BookTests
    {
        [Fact]
        public void Copy_ReturnsIndependentObject()
        {
            var original = new Book { Id = 5, Title = "Старое", Pages = 10 };

            Book copy = original.Copy();
            copy.Title = "Новое";

            Assert.Equal("Старое", original.Title);   // оригинал не изменился
            Assert.Equal(5, copy.Id);
        }

        [Fact]
        public void ChangingTitle_RaisesPropertyChanged()
        {
            var book = new Book();

            Assert.PropertyChanged(book, nameof(Book.Title), () => book.Title = "Тест");
        }
    }
}

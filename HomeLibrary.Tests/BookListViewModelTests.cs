using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using HomeLibrary.Models;
using HomeLibrary.Services;
using HomeLibrary.ViewModels;
using Moq;

namespace HomeLibrary.Tests
{
    public class BookListViewModelTests
    {
        private readonly Mock<IBookRepository> _repository = new();
        private readonly Mock<INavigationService> _navigation = new();
        private readonly Mock<IDialogService> _dialog = new();

        private static Book MakeBook(int id, int pages, bool isRead) =>
            new Book { Id = id, Title = $"Книга {id}", Author = "А", Year = 2000, Pages = pages, IsRead = isRead };

        private (BookListViewModel vm, ObservableCollection<Book> books) CreateViewModel(params Book[] initial)
        {
            var books = new ObservableCollection<Book>(initial);
            _repository.Setup(r => r.Books).Returns(books);   // Moq: репозиторий отдаёт нашу коллекцию
            var vm = new BookListViewModel(_repository.Object, _navigation.Object, _dialog.Object);
            return (vm, books);
        }

        // ---- Вычисляемые показатели ----

        [Fact]
        public void Totals_CountAllBooks_AndSumPagesOnlyOfReadBooks()
        {
            var (vm, _) = CreateViewModel(MakeBook(1, 100, true), MakeBook(2, 200, false), MakeBook(3, 50, true));

            Assert.Equal(3, vm.TotalBooks);
            Assert.Equal(150, vm.ReadPages);
        }

        [Fact]
        public void Totals_ForEmptyList_AreZero()
        {
            var (vm, _) = CreateViewModel();

            Assert.Equal(0, vm.TotalBooks);
            Assert.Equal(0, vm.ReadPages);
        }

        [Fact]
        public void MarkingBookAsRead_UpdatesReadPages_AndRaisesPropertyChanged()
        {
            var (vm, books) = CreateViewModel(MakeBook(1, 100, true), MakeBook(2, 200, false));
            var raised = new List<string?>();
            vm.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

            books[1].IsRead = true;

            Assert.Equal(300, vm.ReadPages);
            Assert.Contains(nameof(vm.ReadPages), raised);
        }

        [Fact]
        public void AddingBook_RaisesPropertyChangedForTotalBooks()
        {
            var (vm, books) = CreateViewModel(MakeBook(1, 100, true));
            var raised = new List<string?>();
            vm.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

            books.Add(MakeBook(2, 10, false));

            Assert.Equal(2, vm.TotalBooks);
            Assert.Contains(nameof(vm.TotalBooks), raised);
        }

        // ---- Доступность команд ----

        [Fact]
        public void EditAndDeleteCommands_AreDisabledWithoutSelection_AndEnabledWithSelection()
        {
            var book = MakeBook(1, 100, true);
            var (vm, _) = CreateViewModel(book);

            Assert.False(vm.EditBookCommand.CanExecute(null));
            Assert.False(vm.DeleteBookCommand.CanExecute(null));

            vm.SelectedBook = book;

            Assert.True(vm.EditBookCommand.CanExecute(null));
            Assert.True(vm.DeleteBookCommand.CanExecute(null));
        }

        // ---- Удаление ----

        [Fact]
        public async Task Delete_WhenUserDeclines_DoesNotCallRepository()
        {
            var book = MakeBook(1, 100, true);
            var (vm, _) = CreateViewModel(book);
            _dialog.Setup(d => d.Confirm(It.IsAny<string>(), It.IsAny<string>())).Returns(false);
            vm.SelectedBook = book;

            await vm.DeleteBookCommand.ExecuteAsync(null);

            _repository.Verify(r => r.RemoveAsync(It.IsAny<Book>()), Times.Never);
        }

        [Fact]
        public async Task Delete_WhenUserConfirms_RemovesSelectedBook()
        {
            var book = MakeBook(1, 100, true);
            var (vm, _) = CreateViewModel(book);
            _dialog.Setup(d => d.Confirm(It.IsAny<string>(), It.IsAny<string>())).Returns(true);
            vm.SelectedBook = book;

            await vm.DeleteBookCommand.ExecuteAsync(null);

            _repository.Verify(r => r.RemoveAsync(book), Times.Once);
        }

        [Fact]
        public async Task Delete_WhenRepositoryThrows_ShowsError_AndDoesNotCrash()
        {
            var book = MakeBook(1, 100, true);
            var (vm, _) = CreateViewModel(book);
            _dialog.Setup(d => d.Confirm(It.IsAny<string>(), It.IsAny<string>())).Returns(true);
            _repository.Setup(r => r.RemoveAsync(It.IsAny<Book>())).ThrowsAsync(new Exception("DB error"));
            vm.SelectedBook = book;

            await vm.DeleteBookCommand.ExecuteAsync(null);

            _dialog.Verify(d => d.ShowError(It.Is<string>(m => m.Contains("DB error")), It.IsAny<string>()), Times.Once);
        }

        // ---- Навигация ----

        [Fact]
        public void EditCommand_NavigatesToEditScreen()
        {
            var book = MakeBook(1, 100, true);
            var (vm, _) = CreateViewModel(book);
            vm.SelectedBook = book;

            vm.EditBookCommand.Execute(null);

            _navigation.Verify(n => n.NavigateTo<BookEditViewModel>(
                It.IsAny<Action<BookEditViewModel>>(), It.IsAny<bool>()), Times.Once);
        }
    }
}

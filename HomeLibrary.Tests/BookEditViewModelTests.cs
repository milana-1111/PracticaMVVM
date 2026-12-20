using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HomeLibrary.Models;
using HomeLibrary.Services;
using HomeLibrary.ViewModels;
using Moq;

namespace HomeLibrary.Tests
{
    public class BookEditViewModelTests
    {
        // Moq-заглушки вместо реальной БД, навигации и диалогов
        private readonly Mock<IBookRepository> _repository = new();
        private readonly Mock<INavigationService> _navigation = new();
        private readonly Mock<IDialogService> _dialog = new();

        private BookEditViewModel CreateViewModel()
        {
            var vm = new BookEditViewModel(_repository.Object, _navigation.Object, _dialog.Object);
            vm.Initialize(null);   // режим создания
            return vm;
        }

        private static void FillValidForm(BookEditViewModel vm)
        {
            vm.Title = "Тест";
            vm.Author = "Автор";
            vm.YearText = "2000";
            vm.PagesText = "100";
        }

        //Уязвимое место 1: граничные значения при вводе

        [Theory]
        [InlineData("999", false)]    // меньше минимального года
        [InlineData("1000", true)]    // нижняя граница
        [InlineData("2000", true)]
        [InlineData("-5", false)]
        [InlineData("abc", false)]
        [InlineData("", false)]
        public void YearText_BoundaryValues_ControlSaveAvailability(string year, bool expectedCanSave)
        {
            var vm = CreateViewModel();
            FillValidForm(vm);

            vm.YearText = year;

            Assert.Equal(expectedCanSave, vm.SaveCommand.CanExecute(null));
        }

        [Fact]
        public void YearText_CurrentYear_IsValid_NextYear_IsInvalid()
        {
            var vm = CreateViewModel();
            FillValidForm(vm);

            vm.YearText = DateTime.Now.Year.ToString();
            Assert.True(vm.SaveCommand.CanExecute(null));

            vm.YearText = (DateTime.Now.Year + 1).ToString();
            Assert.False(vm.SaveCommand.CanExecute(null));
        }

        [Theory]
        [InlineData("0", false)]
        [InlineData("-1", false)]
        [InlineData("1", true)]
        [InlineData("12.5", false)]
        [InlineData("abc", false)]
        public void PagesText_BoundaryValues_ControlSaveAvailability(string pages, bool expectedCanSave)
        {
            var vm = CreateViewModel();
            FillValidForm(vm);

            vm.PagesText = pages;

            Assert.Equal(expectedCanSave, vm.SaveCommand.CanExecute(null));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void EmptyTitle_BlocksSave_AndShowsHint(string title)
        {
            var vm = CreateViewModel();
            FillValidForm(vm);

            vm.Title = title;

            Assert.False(vm.SaveCommand.CanExecute(null));
            Assert.Contains("название", vm.FormError);
        }

        //Уязвимое место 2: ошибка базы данных

        [Fact]
        public async Task Save_WhenRepositoryThrows_ShowsErrorAndStaysOnScreen()
        {
            // Arrange: репозиторий "падает"
            _repository.Setup(r => r.AddAsync(It.IsAny<Book>()))
                       .ThrowsAsync(new InvalidOperationException("DB error"));
            var vm = CreateViewModel();
            FillValidForm(vm);

            // Act
            await vm.SaveCommand.ExecuteAsync(null);

            // Assert: показали сообщение и не ушли с экрана
            _dialog.Verify(d => d.ShowError(It.Is<string>(m => m.Contains("DB error")), It.IsAny<string>()), Times.Once);
            _navigation.Verify(n => n.GoBack(), Times.Never);
        }

        [Fact]
        public async Task Save_InEditMode_WhenUpdateFails_DoesNotChangeOriginalBook()
        {
            var original = new Book { Id = 1, Title = "Старое", Author = "А", Year = 2000, Pages = 100 };
            _repository.Setup(r => r.UpdateAsync(It.IsAny<Book>()))
                       .ThrowsAsync(new Exception("fail"));
            var vm = CreateViewModel();
            vm.Initialize(original);
            vm.Title = "Новое";

            await vm.SaveCommand.ExecuteAsync(null);

            Assert.Equal("Старое", original.Title);   // на экране ничего не испортилось
        }

        [Fact]
        public async Task Save_WithValidData_AddsBookAndGoesBack()
        {
            var vm = CreateViewModel();
            FillValidForm(vm);

            await vm.SaveCommand.ExecuteAsync(null);

            _repository.Verify(r => r.AddAsync(It.Is<Book>(b => b.Title == "Тест" && b.Pages == 100)), Times.Once);
            _navigation.Verify(n => n.GoBack(), Times.Once);
        }

        //Уязвимое место 3: команда во время выполнения операции

        [Fact]
        public async Task SaveCommand_IsBlockedWhileRunning()
        {
            var tcs = new TaskCompletionSource();
            _repository.Setup(r => r.AddAsync(It.IsAny<Book>())).Returns(tcs.Task);
            var vm = CreateViewModel();
            FillValidForm(vm);

            Task running = vm.SaveCommand.ExecuteAsync(null);
            Assert.False(vm.SaveCommand.CanExecute(null));   // пока идёт сохранение - нельзя нажать повторно

            tcs.SetResult();
            await running;
            Assert.True(vm.SaveCommand.CanExecute(null));
        }

        //Уведомления о смене свойств

        [Fact]
        public void ChangingTitle_RaisesPropertyChangedForFormError()
        {
            var vm = CreateViewModel();
            var raised = new List<string?>();
            vm.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

            vm.Title = "Новое название";

            Assert.Contains(nameof(vm.FormError), raised);
        }
    }
}

using System;
using System.Linq;
using System.Windows;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp
{
    public partial class BookWindow : Window
    {
        private Book _currentBook;

        public BookWindow(Book book)
        {
            InitializeComponent();
            _currentBook = book ?? new Book();
            LoadDropdowns();

            if (book != null)
            {
                TxtTitle.Text = book.Title;
                TxtYear.Text = book.PublishYear.ToString();
                TxtQuantity.Text = book.QuantityInStock.ToString();
                TxtISBN.Text = book.ISBN; // Загружаем ISBN при редактировании
                CmbAuthor.SelectedValue = book.AuthorId;
                CmbGenre.SelectedValue = book.GenreId;
            }
        }

        private void LoadDropdowns()
        {
            using (var db = new LibraryContext())
            {
                CmbAuthor.ItemsSource = db.Authors.ToList();
                CmbAuthor.SelectedValuePath = "Id";

                CmbGenre.ItemsSource = db.Genres.ToList();
                CmbGenre.SelectedValuePath = "Id";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTitle.Text) || CmbAuthor.SelectedValue == null || CmbGenre.SelectedValue == null)
            {
                MessageBox.Show("Заполните обязательные поля (Название, Автор, Жанр)!");
                return;
            }

            _currentBook.Title = TxtTitle.Text;
            _currentBook.PublishYear = int.TryParse(TxtYear.Text, out int y) ? y : 0;
            _currentBook.QuantityInStock = int.TryParse(TxtQuantity.Text, out int q) ? q : 0;

            // Если поле пустое, сохраняем "Без ISBN", чтобы база не ругалась
            _currentBook.ISBN = string.IsNullOrWhiteSpace(TxtISBN.Text) ? "Без ISBN" : TxtISBN.Text;

            _currentBook.AuthorId = (int)CmbAuthor.SelectedValue;
            _currentBook.GenreId = (int)CmbGenre.SelectedValue;

            using (var db = new LibraryContext())
            {
                if (_currentBook.Id == 0)
                    db.Books.Add(_currentBook);
                else
                    db.Books.Update(_currentBook);

                db.SaveChanges(); // Теперь ошибка не появится!
            }

            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
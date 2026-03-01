using System.Linq;
using System.Windows;
using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            using (var db = new LibraryContext())
            {
                db.Database.EnsureCreated(); // Создает БД при первом запуске
            }
            LoadData();
        }

        private void LoadData()
        {
            using (var db = new LibraryContext())
            {
                var authors = db.Authors.ToList();
                authors.Insert(0, new Author { Id = 0, FirstName = "Все", LastName = "" });
                CmbAuthors.ItemsSource = authors;
                CmbAuthors.SelectedIndex = 0;

                var genres = db.Genres.ToList();
                genres.Insert(0, new Genre { Id = 0, Name = "Все" });
                CmbGenres.ItemsSource = genres;
                CmbGenres.SelectedIndex = 0;

                ApplyFilters();
            }
        }

        private void FilterData(object sender, RoutedEventArgs e) => ApplyFilters();

        private void ApplyFilters()
        {
            using (var db = new LibraryContext())
            {
                var query = db.Books.Include(b => b.Author).Include(b => b.Genre).AsQueryable();

                // Поиск по названию
                if (!string.IsNullOrWhiteSpace(SearchBox.Text))
                    query = query.Where(b => b.Title.Contains(SearchBox.Text));

                // Фильтр по автору
                if (CmbAuthors.SelectedItem is Author selectedAuthor && selectedAuthor.Id != 0)
                    query = query.Where(b => b.AuthorId == selectedAuthor.Id);

                // Фильтр по жанру
                if (CmbGenres.SelectedItem is Genre selectedGenre && selectedGenre.Id != 0)
                    query = query.Where(b => b.GenreId == selectedGenre.Id);

                BooksGrid.ItemsSource = query.ToList();
            }
        }

        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            CmbAuthors.SelectedIndex = 0;
            CmbGenres.SelectedIndex = 0;
            ApplyFilters();
        }

        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            var bookWindow = new BookWindow(null);
            if (bookWindow.ShowDialog() == true) LoadData();
        }

        private void EditBook_Click(object sender, RoutedEventArgs e)
        {
            if (BooksGrid.SelectedItem is Book selectedBook)
            {
                var bookWindow = new BookWindow(selectedBook);
                if (bookWindow.ShowDialog() == true) LoadData();
            }
            else MessageBox.Show("Выберите книгу для редактирования.");
        }

        private void DeleteBook_Click(object sender, RoutedEventArgs e)
        {
            if (BooksGrid.SelectedItem is Book selectedBook)
            {
                if (MessageBox.Show("Удалить книгу?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    using (var db = new LibraryContext())
                    {
                        db.Books.Remove(selectedBook);
                        db.SaveChanges();
                    }
                    LoadData();
                }
            }
        }

        // Заглушки для открытия других окон. Вам нужно будет создать AuthorWindow и GenreWindow по аналогии с BookWindow.
        private void ManageAuthors_Click(object sender, RoutedEventArgs e)
        {
            var authorWindow = new AuthorWindow();
            authorWindow.ShowDialog();
            LoadData(); // Обновляем выпадающий список авторов после закрытия окна
        }

        private void ManageGenres_Click(object sender, RoutedEventArgs e)
        {
            var genreWindow = new GenreWindow();
            genreWindow.ShowDialog();
            LoadData(); // Обновляем выпадающий список жанров
        }
    }
}
using System.Linq;
using System.Windows;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp
{
    public partial class GenreWindow : Window
    {
        public GenreWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadGenres();
        }

        private void LoadGenres()
        {
            using (var db = new LibraryContext())
            {
                GenresGrid.ItemsSource = db.Genres.ToList();
            }
        }

        private void AddGenre_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text))
            {
                MessageBox.Show("Введите название жанра!");
                return;
            }

            using (var db = new LibraryContext())
            {
                var genre = new Genre
                {
                    Name = TxtName.Text,
                    Description = TxtDescription.Text
                };
                db.Genres.Add(genre);
                db.SaveChanges();
            }
            LoadGenres();
            TxtName.Text = ""; TxtDescription.Text = "";
        }

        private void DeleteGenre_Click(object sender, RoutedEventArgs e)
        {
            if (GenresGrid.SelectedItem is Genre selectedGenre)
            {
                using (var db = new LibraryContext())
                {
                    db.Genres.Remove(selectedGenre);
                    db.SaveChanges();
                }
                LoadGenres();
            }
        }
    }
}
using System.Linq;
using System.Windows;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp
{
    public partial class AuthorWindow : Window
    {
        public AuthorWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadAuthors();
        }

        private void LoadAuthors()
        {
            using (var db = new LibraryContext())
            {
                AuthorsGrid.ItemsSource = db.Authors.ToList();
            }
        }

        private void AddAuthor_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtFirstName.Text) || string.IsNullOrWhiteSpace(TxtLastName.Text))
            {
                MessageBox.Show("Введите имя и фамилию автора!");
                return;
            }

            using (var db = new LibraryContext())
            {
                var author = new Author
                {
                    FirstName = TxtFirstName.Text,
                    LastName = TxtLastName.Text,
                    Country = TxtCountry.Text,
                    BirthDate = System.DateTime.Now // Для упрощения
                };
                db.Authors.Add(author);
                db.SaveChanges();
            }
            LoadAuthors();
            TxtFirstName.Text = ""; TxtLastName.Text = ""; TxtCountry.Text = "";
        }

        private void DeleteAuthor_Click(object sender, RoutedEventArgs e)
        {
            if (AuthorsGrid.SelectedItem is Author selectedAuthor)
            {
                using (var db = new LibraryContext())
                {
                    db.Authors.Remove(selectedAuthor);
                    db.SaveChanges(); // Каскадное удаление удалит и все книги этого автора (по заданию)
                }
                LoadAuthors();
            }
        }
    }
}
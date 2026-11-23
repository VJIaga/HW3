using HW2;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;

namespace LibraryApp
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Book> _allBooks;

        private ICollectionView _booksView;

        public MainWindow()
        {
            InitializeComponent();

            _allBooks = new ObservableCollection<Book>
            {
                new Book { Title = "Война и мир", Author = "Лев Толстой", Year = 1869, Genre = "Роман" },
                new Book { Title = "Преступление и наказание", Author = "Федор Достоевский", Year = 1866, Genre = "Роман" },
                new Book { Title = "Мастер и Маргарита", Author = "Михаил Булгаков", Year = 1967, Genre = "Мистика" },
                new Book { Title = "1984", Author = "Джордж Оруэлл", Year = 1949, Genre = "Антиутопия" },
                new Book { Title = "Гарри Поттер и философский камень", Author = "Джоан Роулинг", Year = 1997, Genre = "Фэнтези" },
                new Book { Title = "Хоббит", Author = "Джон Толкин", Year = 1937, Genre = "Фэнтези" },
                new Book { Title = "Дюна", Author = "Фрэнк Герберт", Year = 1965, Genre = "Фантастика" },
                new Book { Title = "Метро 2033", Author = "Дмитрий Глуховский", Year = 2005, Genre = "Постапокалипсис" }
            };

            _booksView = CollectionViewSource.GetDefaultView(_allBooks);

            BooksListBox.ItemsSource = _booksView;
        }

        private void SearchTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            string searchText = SearchTextBox.Text;

            if (string.IsNullOrWhiteSpace(searchText))
            {
                _booksView.Filter = null;
                return;
            }

            _booksView.Filter = item =>
            {
                if (item is Book book)
                {
                    bool matchTitle = book.Title.IndexOf(searchText, System.StringComparison.OrdinalIgnoreCase) >= 0;
                    bool matchAuthor = book.Author.IndexOf(searchText, System.StringComparison.OrdinalIgnoreCase) >= 0;
                    bool matchGenre = book.Genre.IndexOf(searchText, System.StringComparison.OrdinalIgnoreCase) >= 0;
                    bool matchYear = book.Year.ToString().Contains(searchText);

                    return matchTitle || matchAuthor || matchGenre || matchYear;
                }
                return false;
            };
        }
    }
}
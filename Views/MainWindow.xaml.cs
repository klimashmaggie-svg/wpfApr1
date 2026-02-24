using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using WpfAppPractical1.Data;
using WpfAppPractical1.Models;

namespace WpfAppPractical1;

public partial class MainWindow : Window
{
    AppDbContext db = new AppDbContext();

    public MainWindow()
    {
        InitializeComponent();
        LoadFilters();
        LoadData();
    }

    void LoadFilters()
    {
        var authors = db.Authors.Select(a => new
        {
            a.Id,
            FullName = a.FirstName + " " + a.LastName
        }).ToList();

        authors.Insert(0, new { Id = 0, FullName = "Все авторы" });
        AuthorFilterComboBox.ItemsSource = authors;
        AuthorFilterComboBox.DisplayMemberPath = "FullName";
        AuthorFilterComboBox.SelectedValuePath = "Id";
        AuthorFilterComboBox.SelectedIndex = 0;

        var genres = db.Genres.Select(g => new
        {
            g.Id,
            g.Name
        }).ToList();

        genres.Insert(0, new { Id = 0, Name = "Все жанры" });
        GenreFilterComboBox.ItemsSource = genres;
        GenreFilterComboBox.DisplayMemberPath = "Name";
        GenreFilterComboBox.SelectedValuePath = "Id";
        GenreFilterComboBox.SelectedIndex = 0;
    }

    void LoadData()
    {
        var query = db.Books
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .AsQueryable();

        string searchText = SearchBox.Text?.ToLower() ?? "";
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            query = query.Where(b => b.Title.ToLower().Contains(searchText));
        }

        if (AuthorFilterComboBox.SelectedValue != null && (int)AuthorFilterComboBox.SelectedValue != 0)
        {
            int authorId = (int)AuthorFilterComboBox.SelectedValue;
            query = query.Where(b => b.AuthorId == authorId);
        }

        if (GenreFilterComboBox.SelectedValue != null && (int)GenreFilterComboBox.SelectedValue != 0)
        {
            int genreId = (int)GenreFilterComboBox.SelectedValue;
            query = query.Where(b => b.GenreId == genreId);
        }

        BooksGrid.ItemsSource = query.Select(b => new
        {
            b.Id,
            b.Title,
            Author = b.Author.FirstName + " " + b.Author.LastName,
            Genre = b.Genre.Name,
            b.PublishYear,
            b.QuantityInStock
        }).ToList();
    }

    private void Refresh(object sender, RoutedEventArgs e)
    {
        db = new AppDbContext();
        LoadFilters();
        LoadData();
    }

    private void AddBook(object sender, RoutedEventArgs e)
    {
        var window = new BookWindow(db);
        if (window.ShowDialog() == true)
        {
            LoadData();
        }
    }

    private void EditBook(object sender, RoutedEventArgs e)
    {
        if (BooksGrid.SelectedItem == null)
        {
            MessageBox.Show("Выберите книгу для редактирования", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        dynamic row = BooksGrid.SelectedItem;
        int id = row.Id;

        var book = db.Books.Find(id);
        if (book != null)
        {
            var window = new BookWindow(db, book);
            if (window.ShowDialog() == true)
            {
                LoadData();
            }
        }
    }

    private void DeleteBook(object sender, RoutedEventArgs e)
    {
        if (BooksGrid.SelectedItem == null)
        {
            MessageBox.Show("Выберите книгу для удаления", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var result = MessageBox.Show("Удалить выбранную книгу?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (result == MessageBoxResult.Yes)
        {
            dynamic row = BooksGrid.SelectedItem;
            int id = row.Id;

            var book = db.Books.Find(id);
            if (book != null)
            {
                db.Books.Remove(book);
                db.SaveChanges();
                LoadData();
            }
        }
    }

    private void SearchChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        LoadData();
    }

    private void FilterChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (IsLoaded)
        {
            LoadData();
        }
    }

    private void ResetFilters(object sender, RoutedEventArgs e)
    {
        SearchBox.Clear();
        AuthorFilterComboBox.SelectedIndex = 0;
        GenreFilterComboBox.SelectedIndex = 0;
        LoadData();
    }

    private void ManageAuthors(object sender, RoutedEventArgs e)
    {
        var window = new AuthorWindow();
        window.ShowDialog();
        Refresh(sender, e);
    }

    private void ManageGenres(object sender, RoutedEventArgs e)
    {
        var window = new GenreWindow();
        window.ShowDialog();
        Refresh(sender, e);
    }
}
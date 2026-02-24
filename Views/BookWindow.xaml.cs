using System.Linq;
using System.Windows;
using WpfAppPractical1.Data;
using WpfAppPractical1.Models;

namespace WpfAppPractical1;

public partial class BookWindow : Window
{
    private readonly AppDbContext db;
    private readonly Book book;
    private readonly bool isNewBook;

    public BookWindow(AppDbContext dbContext, Book bookToEdit = null)
    {
        InitializeComponent();
        db = dbContext;
        
        isNewBook = bookToEdit == null;
        book = bookToEdit ?? new Book();

        LoadComboBoxes();
        LoadBookData();
    }

    private void LoadComboBoxes()
    {
        var authors = db.Authors.Select(a => new
        {
            a.Id,
            FullName = a.FirstName + " " + a.LastName
        }).ToList();
        
        AuthorComboBox.ItemsSource = authors;
        AuthorComboBox.SelectedValuePath = "Id";

        var genres = db.Genres.ToList();
        GenreComboBox.ItemsSource = genres;
        GenreComboBox.SelectedValuePath = "Id";
    }

    private void LoadBookData()
    {
        TitleTextBox.Text = book.Title;
        PublishYearTextBox.Text = book.PublishYear.ToString();
        ISBNTextBox.Text = book.ISBN;
        QuantityTextBox.Text = book.QuantityInStock.ToString();

        if (!isNewBook)
        {
            AuthorComboBox.SelectedValue = book.AuthorId;
            GenreComboBox.SelectedValue = book.GenreId;
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
        {
            MessageBox.Show("Введите название книги", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (AuthorComboBox.SelectedValue == null)
        {
            MessageBox.Show("Выберите автора", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (GenreComboBox.SelectedValue == null)
        {
            MessageBox.Show("Выберите жанр", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!int.TryParse(PublishYearTextBox.Text, out int publishYear))
        {
            MessageBox.Show("Введите корректный год издания", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!int.TryParse(QuantityTextBox.Text, out int quantity))
        {
            MessageBox.Show("Введите корректное количество", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        book.Title = TitleTextBox.Text;
        book.AuthorId = (int)AuthorComboBox.SelectedValue;
        book.GenreId = (int)GenreComboBox.SelectedValue;
        book.PublishYear = publishYear;
        book.ISBN = ISBNTextBox.Text;
        book.QuantityInStock = quantity;

        if (isNewBook)
        {
            db.Books.Add(book);
        }

        db.SaveChanges();
        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}

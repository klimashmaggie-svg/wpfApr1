using System.Linq;
using System.Windows;
using WpfAppPractical1.Data;
using WpfAppPractical1.Models;

namespace WpfAppPractical1;

public partial class GenreWindow : Window
{
    private readonly AppDbContext db;
    private Genre selectedGenre;

    public GenreWindow()
    {
        InitializeComponent();
        db = new AppDbContext();
        LoadData();
    }

    private void LoadData()
    {
        GenresGrid.ItemsSource = db.Genres.Select(g => new
        {
            g.Id,
            g.Name,
            g.Description
        }).ToList();
        
        ClearFields();
    }

    private void ClearFields()
    {
        selectedGenre = null;
        NameTextBox.Clear();
        DescriptionTextBox.Clear();
    }

    private void AddGenre_Click(object sender, RoutedEventArgs e)
    {
        ClearFields();
    }

    private void EditGenre_Click(object sender, RoutedEventArgs e)
    {
        if (GenresGrid.SelectedItem == null)
        {
            MessageBox.Show("Выберите жанр для редактирования", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        dynamic row = GenresGrid.SelectedItem;
        int id = row.Id;

        selectedGenre = db.Genres.Find(id);
        if (selectedGenre != null)
        {
            NameTextBox.Text = selectedGenre.Name;
            DescriptionTextBox.Text = selectedGenre.Description;
        }
    }

    private void DeleteGenre_Click(object sender, RoutedEventArgs e)
    {
        if (GenresGrid.SelectedItem == null)
        {
            MessageBox.Show("Выберите жанр для удаления", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var result = MessageBox.Show("Удалить выбранный жанр?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (result == MessageBoxResult.Yes)
        {
            dynamic row = GenresGrid.SelectedItem;
            int id = row.Id;

            var genre = db.Genres.Find(id);
            if (genre != null)
            {
                db.Genres.Remove(genre);
                db.SaveChanges();
                LoadData();
            }
        }
    }

    private void SaveGenre_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameTextBox.Text))
        {
            MessageBox.Show("Введите название жанра", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (selectedGenre == null)
        {
            selectedGenre = new Genre();
            db.Genres.Add(selectedGenre);
        }

        selectedGenre.Name = NameTextBox.Text;
        selectedGenre.Description = DescriptionTextBox.Text;

        db.SaveChanges();
        LoadData();
    }
}

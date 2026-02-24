using System;
using System.Linq;
using System.Windows;
using WpfAppPractical1.Data;
using WpfAppPractical1.Models;

namespace WpfAppPractical1;

public partial class AuthorWindow : Window
{
    private readonly AppDbContext db;
    private Author selectedAuthor;

    public AuthorWindow()
    {
        InitializeComponent();
        db = new AppDbContext();
        LoadData();
    }

    private void LoadData()
    {
        AuthorsGrid.ItemsSource = db.Authors.Select(a => new
        {
            a.Id,
            a.FirstName,
            a.LastName,
            a.BirthDate,
            a.Country
        }).ToList();
        
        ClearFields();
    }

    private void ClearFields()
    {
        selectedAuthor = null;
        FirstNameTextBox.Clear();
        LastNameTextBox.Clear();
        BirthDatePicker.SelectedDate = null;
        CountryTextBox.Clear();
    }

    private void AddAuthor_Click(object sender, RoutedEventArgs e)
    {
        ClearFields();
    }

    private void EditAuthor_Click(object sender, RoutedEventArgs e)
    {
        if (AuthorsGrid.SelectedItem == null)
        {
            MessageBox.Show("Выберите автора для редактирования", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        dynamic row = AuthorsGrid.SelectedItem;
        int id = row.Id;

        selectedAuthor = db.Authors.Find(id);
        if (selectedAuthor != null)
        {
            FirstNameTextBox.Text = selectedAuthor.FirstName;
            LastNameTextBox.Text = selectedAuthor.LastName;
            BirthDatePicker.SelectedDate = selectedAuthor.BirthDate;
            CountryTextBox.Text = selectedAuthor.Country;
        }
    }

    private void DeleteAuthor_Click(object sender, RoutedEventArgs e)
    {
        if (AuthorsGrid.SelectedItem == null)
        {
            MessageBox.Show("Выберите автора для удаления", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var result = MessageBox.Show("Удалить выбранного автора?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (result == MessageBoxResult.Yes)
        {
            dynamic row = AuthorsGrid.SelectedItem;
            int id = row.Id;

            var author = db.Authors.Find(id);
            if (author != null)
            {
                db.Authors.Remove(author);
                db.SaveChanges();
                LoadData();
            }
        }
    }

    private void SaveAuthor_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text) || string.IsNullOrWhiteSpace(LastNameTextBox.Text))
        {
            MessageBox.Show("Введите имя и фамилию автора", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (BirthDatePicker.SelectedDate == null)
        {
            MessageBox.Show("Выберите дату рождения", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (selectedAuthor == null)
        {
            selectedAuthor = new Author();
            db.Authors.Add(selectedAuthor);
        }

        selectedAuthor.FirstName = FirstNameTextBox.Text;
        selectedAuthor.LastName = LastNameTextBox.Text;
        selectedAuthor.BirthDate = BirthDatePicker.SelectedDate.Value;
        selectedAuthor.Country = CountryTextBox.Text;

        db.SaveChanges();
        LoadData();
    }
}

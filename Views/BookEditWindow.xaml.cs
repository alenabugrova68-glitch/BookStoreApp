using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Media3D;
using System.Xml.Linq;
using BookStoreApp.Data;
using BookStoreApp.Models;
using static System.Net.Mime.MediaTypeNames;

namespace BookStoreApp.Views;

public partial class BookEditWindow : Window
{
    private readonly Book _book;
    private readonly bool _isNew;

    public BookEditWindow(Book? book)
    {
        InitializeComponent();
        _isNew = book == null;
        _book = book ?? new Book();
        Title = _isNew ? "Добавление книги" : "Редактирование книги";

        if (!_isNew)
        {
            TitleBox.Text = _book.Title; AuthorBox.Text = _book.Author;
         


GenreBox.Text = _book.Genre;
            IsbnBox.Text = _book.Isbn; PriceBox.Text = _book.Price.ToString();
            StockBox.Text = _book.Stock.ToString();
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleBox.Text) || string.IsNullOrWhiteSpace(AuthorBox.Text)) 
         {
            MessageBox.Show("Название и автор обязательны для заполнения"); return; } 


         if (!decimal.TryParse(PriceBox.Text, out var price) || price < 0)
            { MessageBox.Show("Некорректная цена"); return; }

            if (!int.TryParse(StockBox.Text, out var stock) || stock < 0)
            { MessageBox.Show("Некорректный остаток"); return; }

            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();

            if (_isNew)
                cmd.CommandText = "INSERT INTO Books(Title, Author, Genre, Isbn, Price, Stock) VALUES(@t, @a, @g, @i, @p, @s)"; 
         else
            {
                cmd.CommandText = "UPDATE Books SET Title=@t, Author=@a, Genre=@g, Isbn = @i, Price = @p, Stock = @s WHERE Id = @id"; 
             cmd.Parameters.AddWithValue("@id", _book.Id);
            }

            cmd.Parameters.AddWithValue("@t", TitleBox.Text.Trim());
            cmd.Parameters.AddWithValue("@a", AuthorBox.Text.Trim());
            cmd.Parameters.AddWithValue("@g", GenreBox.Text.Trim());
            cmd.Parameters.AddWithValue("@i", IsbnBox.Text.Trim());
            cmd.Parameters.AddWithValue("@p", price);
            cmd.Parameters.AddWithValue("@s", stock);
            cmd.ExecuteNonQuery();

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult
   = false; Close();
        }
    }
  
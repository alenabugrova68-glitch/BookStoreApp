using System;
using System.Collections.Generic;
using System.Windows;
using BookStoreApp.Data;
using BookStoreApp.Models;
 

using BookStoreApp.Models; 
  
 namespace BookStoreApp.Views;

public partial class OrderWindow : Window
{
    private readonly List<Client> _clients = new();
    private readonly List<Book> _books = new();

    public OrderWindow()
    {
        InitializeComponent();
        LoadData();
        ClientCombo.SelectionChanged += (_, _) => UpdateSum();
        BookCombo.SelectionChanged += (_, _) => UpdateSum();
        QtyBox.TextChanged += (_, _) => UpdateSum();
        UpdateSum();
    }

    private void LoadData()
    {
        using var conn = DatabaseHelper.GetConnection();
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "SELECT Id, FullName, Phone, Email FROM Clients ORDER BY FullName"; 
             using var r = cmd.ExecuteReader();
            while (r.Read())
                _clients.Add(new Client
                {
                    Id = r.GetInt32(0),
                    FullName =r.GetString(1),
                    Phone = r.IsDBNull(2) ? "" : r.GetString(2),
                    Email =r.IsDBNull(3) ? "" : r.GetString(3)
                });
        }
        ClientCombo.ItemsSource = _clients;

        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "SELECT Id, Title, Author, Price, Stock FROM Books WHERE Stock > 0 ORDER BY Title"; 
             using var r = cmd.ExecuteReader();
            while (r.Read())
                _books.Add(new Book
                {
                    Id = r.GetInt32(0),
                    Title =
r.GetString(1),
                    Author = r.GetString(2),
                    Price = (decimal)r.GetDouble(3),
                    Stock
= r.GetInt32(4)
                });
        }
        BookCombo.ItemsSource = _books;
    }

    private void UpdateSum()
    {
        if (BookCombo.SelectedItem is Book b)
        {
            PriceText.Text = b.Price.ToString("C");
            if (int.TryParse(QtyBox.Text, out var qty) && qty > 0)
                SumText.Text = (b.Price * qty).ToString("C");
            else SumText.Text = "—";
        }
        else { PriceText.Text = "—"; SumText.Text = "—"; }
    } 

 
 
  
     private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (ClientCombo.SelectedItem is not Client c)
        {
            MessageBox.Show("Выберите клиента"); return;
        }
        if (BookCombo.SelectedItem is not Book b)
        {
            MessageBox.Show("Выберите книгу"); return; } 
         if (!int.TryParse(QtyBox.Text, out var qty) || qty <= 0)
            {
                MessageBox.Show("Введите корректное количество"); return;
            }
            if (qty > b.Stock)
            {
                MessageBox.Show($"На складе только {b.Stock} шт. книги «{ b.Title}»"); return; } 
   

         var total = b.Price * qty;
                using var conn = DatabaseHelper.GetConnection();
                using var tx = conn.BeginTransaction();

                try
                {
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = "INSERT INTO Orders(ClientId, BookId, Quantity, OrderDate, TotalSum) VALUES(@c, @b, @q, @d, @t)"; 
                        cmd.Parameters.AddWithValue("@c", c.Id);
                        cmd.Parameters.AddWithValue("@b", b.Id);
                        cmd.Parameters.AddWithValue("@q", qty);
                        cmd.Parameters.AddWithValue("@d", DateTime.Now.ToString("yyyy MM - dd HH: mm:ss")); 
       
                        cmd.Parameters.AddWithValue("@t", total);
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = "UPDATE Books SET Stock = Stock - @q WHERE  Id = @id"; 
                        cmd.Parameters.AddWithValue("@q", qty);
                        cmd.Parameters.AddWithValue("@id", b.Id);
                        cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    MessageBox.Show("Ошибка при оформлении заказа: " + ex.Message);
                    return;
                }

                MessageBox.Show($"Заказ оформлен.\nКлиент: {c.FullName}\nКнига: «{ b.Title}» — { qty} шт.\nСумма: { total: C}", "Готово", MessageBoxButton.OK, 
   MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }

            private void Cancel_Click(object sender, RoutedEventArgs e)
            {
                DialogResult
      


       = false; Close();
            }
        }

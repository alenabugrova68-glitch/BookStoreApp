using System;
using System.Collections.Generic;
using System.Windows;
using BookStoreApp.Data;
using BookStoreApp.Models;
using BookStoreApp.Services;

namespace BookStoreApp.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        UserInfoText.Text = $"Пользователь: {AuthService.CurrentUser?.Login}" + 
                             $"({(AuthService.CurrentUser?.IsAdmin
== true ? "Администратор" : "Продавец")})";
        LoadBooks();
        LoadClients();
        LoadOrders();
    }

    // ==================== КНИГИ ==================== 
    private void LoadBooks(string search = "")
    {
        var books = new List<Book>();
        using var conn = DatabaseHelper.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT Id, Title, Author, Genre, Isbn, Price, Stock 
FROM Books 
                             WHERE Title LIKE @s OR Author LIKE @s OR Genre LIKE 
@s ORDER BY Title";
        cmd.Parameters.AddWithValue("@s", "%" + search + "%");
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            books.Add(new Book
            {
                Id = r.GetInt32(0),
                Title = r.GetString(1),
                Author =
r.GetString(2),
                Genre = r.IsDBNull(3) ? "" : r.GetString(3),
                Isbn =
r.IsDBNull(4) ? "" : r.GetString(4),
                Price = (decimal)r.GetDouble(5),
                Stock = r.GetInt32(6)
            });
        }
        BooksGrid.ItemsSource = books;
    }

    private void Search_Click(object sender, RoutedEventArgs
e) => LoadBooks(SearchBox.Text.Trim());
    private void ResetSearch_Click(object sender, RoutedEventArgs e)
    {
        SearchBox.Text = ""; LoadBooks();
    } 

 
 
     private void AddBook_Click(object sender, RoutedEventArgs e)
    {
        var win = new BookEditWindow(null) { Owner = this };
        if (win.ShowDialog() == true) LoadBooks();
    }

    private void EditBook_Click(object sender, RoutedEventArgs e)
    {
        if (BooksGrid.SelectedItem is not Book b)
        {
            MessageBox.Show("Выберите книгу в таблице"); return; } 

        var win = new BookEditWindow(b) { Owner = this };
            if (win.ShowDialog() == true) LoadBooks();
        }

        private void DeleteBook_Click(object sender, RoutedEventArgs e)
        {
            if (BooksGrid.SelectedItem is not Book b)
            {
                MessageBox.Show("Выберите книгу в таблице"); return; } 
            if (MessageBox.Show($"Удалить «{b.Title}»?", "Подтверждение",
MessageBoxButton.YesNo, MessageBoxImage.Question) !=
MessageBoxResult.Yes) return;

                using var conn = DatabaseHelper.GetConnection();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "DELETE FROM Books WHERE Id = @id";
                cmd.Parameters.AddWithValue("@id", b.Id);
                cmd.ExecuteNonQuery();
                LoadBooks();
            }

            // ==================== КЛИЕНТЫ ==================== 
            private void LoadClients()
            {
                var clients = new List<Client>();
                using var conn = DatabaseHelper.GetConnection();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT Id, FullName, Phone, Email FROM Clients ORDER BY FullName"; 
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    clients.Add(new Client
                    {
                        Id = r.GetInt32(0),
                        FullName = r.GetString(1),
                        Phone = r.IsDBNull(2) ? "" : r.GetString(2),
                        Email =
       r.IsDBNull(3) ? "" : r.GetString(3)
                    });
                }
                ClientsGrid.ItemsSource = clients;
            }

            private void AddClient_Click(object sender, RoutedEventArgs e)
            {
                var win = new ClientEditWindow { Owner = this };
                if (win.ShowDialog() == true) LoadClients();
            }

            private void RefreshClients_Click(object sender, RoutedEventArgs
  
   


e) => LoadClients();

            // ==================== ЗАКАЗЫ ==================== 
            private void LoadOrders()
            {
                var orders = new List<Order>();
                using var conn = DatabaseHelper.GetConnection();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @" 
             SELECT o.Id, o.ClientId, o.BookId, o.Quantity, o.OrderDate, 
o.TotalSum, 
                    c.FullName AS ClientName, b.Title AS BookTitle 
             FROM Orders o 
             JOIN Clients c ON c.Id = o.ClientId 
             JOIN Books b ON b.Id = o.BookId 
             ORDER BY o.OrderDate DESC";
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    orders.Add(new Order
                    {
                        Id = r.GetInt32(0),
                        ClientId = r.GetInt32(1),
                        BookId =
       r.GetInt32(2),
                        Quantity = r.GetInt32(3),
                        OrderDate =
       DateTime.Parse(r.GetString(4)),
                        TotalSum = (decimal)r.GetDouble(5),
                        ClientName =
       r.GetString(6),
                        BookTitle = r.GetString(7)
                    });
                }
                OrdersGrid.ItemsSource = orders;
            }

            private void NewOrder_Click(object sender, RoutedEventArgs e)
            {
                var win = new OrderWindow { Owner = this };
                if (win.ShowDialog() == true) { LoadOrders(); LoadBooks(); }
            }

            private void RefreshOrders_Click(object sender, RoutedEventArgs
       e) => LoadOrders();

            // ==================== ОТЧЁТЫ ==================== 
            private void ShowReport_Click(object sender, RoutedEventArgs e)
            {
                var rows = new List<object>();
                decimal totalSum = 0;
                int totalSold = 0;

                using var conn = DatabaseHelper.GetConnection();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @" 
             SELECT b.Title, b.Stock, IFNULL(SUM(o.Quantity), 0) AS Sold, 
IFNULL(SUM(o.TotalSum), 0) AS Revenue 
             FROM Books b LEFT JOIN Orders o ON o.BookId = b.Id 
             GROUP BY b.Id ORDER BY Revenue DESC";
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                   
       


             var sold = r.GetInt32(2);
                    var revenue = (decimal)r.GetDouble(3);
                    totalSold += sold;
                    totalSum += revenue;
                    rows.Add(new
                    {
                        Книга = r.GetString(0),
                        Остаток = r.GetInt32(1),
                        Продано = sold,
                        Выручка = revenue
                    });
                }

                ReportGrid.ItemsSource = rows;
                ReportText.Text = $"Всего продано экземпляров: {totalSold}, общая выручка: { totalSum: C}"; 
            }

            // ==================== МЕНЮ ==================== 
            private void Exit_Click(object sender, RoutedEventArgs e) => Close();
            private void About_Click(object sender, RoutedEventArgs e) =>
                MessageBox.Show("Программа «Книжный магазин»\nКурсовой проект, 2026\nАвторы: Бугрова А.Е., Кордобовский Д.А.", 
       
                    "О программе", MessageBoxButton.OK, MessageBoxImage.Information);
        }

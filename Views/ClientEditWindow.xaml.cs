using System.Windows;
using BookStoreApp.Data;

namespace BookStoreApp.Views;

public partial class ClientEditWindow : Window
{
    public ClientEditWindow() { InitializeComponent(); }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(FullNameBox.Text))
        { MessageBox.Show("ФИО обязательно для заполнения"); return; }

        using var conn = DatabaseHelper.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO Clients(FullName, Phone, Email) VALUES(@f, @p, @e)"; 
         cmd.Parameters.AddWithValue("@f", FullNameBox.Text.Trim());
        cmd.Parameters.AddWithValue("@p", PhoneBox.Text.Trim());
        cmd.Parameters.AddWithValue("@e", EmailBox.Text.Trim());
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

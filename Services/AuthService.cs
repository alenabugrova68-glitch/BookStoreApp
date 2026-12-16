using BookStoreApp.Data;
using BookStoreApp.Models;

namespace BookStoreApp.Services;

public static class AuthService
{
    public static User? CurrentUser { get; private set; }

    public static bool Login(string login, string password)
    {
        using var conn = DatabaseHelper.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, Login, PasswordHash, IsAdmin FROM Users WHERE Login = @l"; 
         cmd.Parameters.AddWithValue("@l", login);

        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return false;

        var hash = reader.GetString(2);
        if (hash != DatabaseInitializer.Hash(password)) return false;

        CurrentUser = new User
        {
            Id = reader.GetInt32(0),
          



             Login = reader.GetString(1),
            PasswordHash = hash,
            IsAdmin = reader.GetInt32(3) == 1
        };
        return true;
    }
}
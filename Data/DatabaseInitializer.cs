

namespace BookStoreApp.Data;

public static class DatabaseInitializer
{
    public static void Initialize()
    {
        using var conn = DatabaseHelper.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @" 
             CREATE TABLE IF NOT EXISTS Users ( 
                 Id INTEGER PRIMARY KEY AUTOINCREMENT, 
                 Login TEXT NOT NULL UNIQUE, 
                 PasswordHash TEXT NOT NULL, 
                 IsAdmin INTEGER NOT NULL DEFAULT 0 
             ); 
             CREATE TABLE IF NOT EXISTS Books ( 
                 Id INTEGER PRIMARY KEY AUTOINCREMENT, 
                 Title TEXT NOT NULL, 
                 Author TEXT NOT NULL, 
                 Genre TEXT, 
                 Isbn TEXT, 
                 Price REAL NOT NULL DEFAULT 0, 
                 Stock INTEGER NOT NULL DEFAULT 0 
             ); 
             CREATE TABLE IF NOT EXISTS Clients ( 
                 Id INTEGER PRIMARY KEY AUTOINCREMENT, 
                 FullName TEXT NOT NULL, 
                 Phone TEXT, 
                 Email TEXT 
             ); 
             CREATE TABLE IF NOT EXISTS Orders ( 
                 Id INTEGER PRIMARY KEY AUTOINCREMENT, 
                 ClientId INTEGER NOT NULL, 
                 BookId INTEGER NOT NULL, 
                 Quantity INTEGER NOT NULL, 
                 OrderDate TEXT NOT NULL, 
                 TotalSum REAL NOT NULL 
             ); 
         ";
        cmd.ExecuteNonQuery();

        AddUserIfNotExists("admin", Hash("admin"), true);
        AddUserIfNotExists("seller", Hash("seller"), false);
    } 
 
 
  
     private static void AddUserIfNotExists(string login, string hash, bool
isAdmin)
    {
        using var conn = DatabaseHelper.GetConnection();
        using var check = conn.CreateCommand();
        check.CommandText = "SELECT COUNT(*) FROM Users WHERE Login = @l";
        check.Parameters.AddWithValue("@l", login);
        var exists = Convert.ToInt64(check.ExecuteScalar()) > 0;
        if (exists) return;

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO Users(Login, PasswordHash, IsAdmin) VALUES(@l, @p, @a)"; 
         cmd.Parameters.AddWithValue("@l", login);
        cmd.Parameters.AddWithValue("@p", hash);
        cmd.Parameters.AddWithValue("@a", isAdmin ? 1 : 0);
        cmd.ExecuteNonQuery();
    }

    public static string Hash(string input)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        var bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }
}
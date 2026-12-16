using Microsoft.Data.Sqlite;

namespace BookStoreApp.Data;

public static class DatabaseHelper
{
    public static string ConnectionString => "Data Source=bookstore.db";

    public static SqliteConnection GetConnection()
    {
        var conn = new SqliteConnection(ConnectionString);



         conn.Open();
        return conn;
    }
}

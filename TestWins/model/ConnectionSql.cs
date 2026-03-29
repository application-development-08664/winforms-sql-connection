namespace TestWins.Model;

// dotnet add package MySql.Data
using MySql.Data.MySqlClient;
using System;
using System.Data;

public class ConnectionSql
{
    private readonly string _connectionString = 
        "server=localhost;database=student;uid=root;pwd=root";

    private MySqlConnection _conn;

    public MySqlConnection connectSql()
    {
        try
        {
            Console.WriteLine("Connecting to DB...");

            _conn = new MySqlConnection(_connectionString);

            _conn.Open();

            Console.WriteLine("Database connection successful");

            return _conn;
        }
        catch (MySqlException ex)
        {
            Console.WriteLine("Database Error: " + ex.Message);
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Unexpected Error: " + ex.Message);
            return null;
        }
    }

    public void closeSql()
    {
        try
        {
            if (_conn != null && _conn.State == ConnectionState.Open)
            {
                _conn.Close();
                Console.WriteLine("Connection closed");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error closing connection: " + ex.Message);
        }
    }

    public MySqlConnection getConnection()
    {
        return connectSql();
    }
}

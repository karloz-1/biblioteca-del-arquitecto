using System;
using System.IO;
using Microsoft.Data.Sqlite;

public class Database
{
    private readonly string _connectionString;

    public string RutaBaseDatos { get; }

    public Database()
    {
        string directorio = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        RutaBaseDatos = Path.Combine(directorio, "biblioteca.db");

        SqliteConnectionStringBuilder constructor = new SqliteConnectionStringBuilder
        {
            DataSource = RutaBaseDatos,
            Mode = SqliteOpenMode.ReadWriteCreate,
            ForeignKeys = true
        };

        _connectionString = constructor.ToString();
    }

    public SqliteConnection GetConnection()
    {
        SqliteConnection connection = new SqliteConnection(_connectionString);
        try
        {
            connection.Open();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    public void Initialize()
    {
    }
}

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
        using SqliteConnection connection = GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS libros (
                id INTEGER PRIMARY KEY,
                isbn TEXT NOT NULL UNIQUE,
                titulo TEXT NOT NULL CHECK(length(trim(titulo)) > 0),
                autor TEXT NOT NULL CHECK(length(trim(autor)) > 0),
                anio INTEGER NOT NULL CHECK(anio > 0),
                disponible INTEGER NOT NULL DEFAULT 1 CHECK(disponible IN (0, 1))
            ) STRICT;

            CREATE TABLE IF NOT EXISTS usuarios (
                id INTEGER PRIMARY KEY,
                documento INTEGER NOT NULL UNIQUE CHECK(documento > 0),
                nombre TEXT NOT NULL CHECK(length(trim(nombre)) > 0),
                edad INTEGER NOT NULL CHECK(edad >= 0),
                activo INTEGER NOT NULL DEFAULT 1 CHECK(activo IN (0, 1))
            ) STRICT;

            CREATE TABLE IF NOT EXISTS prestamos (
                id INTEGER PRIMARY KEY,
                libro_id INTEGER,
                usuario_id INTEGER,
                nombre_apellido TEXT NOT NULL,
                fecha_prestamo TEXT NOT NULL,
                fecha_limite TEXT NOT NULL,
                fecha_devolucion TEXT,
                estado TEXT NOT NULL CHECK(estado IN ('Activo', 'Devuelto', 'Vencido')),
                FOREIGN KEY (libro_id) REFERENCES libros(id),
                FOREIGN KEY (usuario_id) REFERENCES usuarios(id)
            ) STRICT;
        ";
        command.ExecuteNonQuery();
    }

    public void Reiniciar()
    {
        using SqliteConnection connection = GetConnection();
        using SqliteTransaction transaction = connection.BeginTransaction();
        try
        {
            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"
                DELETE FROM prestamos;
                DELETE FROM libros;
                DELETE FROM usuarios;
            ";
            command.ExecuteNonQuery();
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}

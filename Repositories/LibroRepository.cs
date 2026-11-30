using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

public class LibroRepository : ILibroRepository
{
    private readonly Database _database;

    public LibroRepository(Database database)
    {
        _database = database;
    }

    public long Crear(Libro libro)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            INSERT INTO libros (isbn, titulo, autor, anio, disponible)
            VALUES ($isbn, $titulo, $autor, $anio, $disponible)
            RETURNING id;
        ";
        command.Parameters.AddWithValue("$isbn", "LIB-" + Guid.NewGuid().ToString("N").ToUpperInvariant());
        command.Parameters.AddWithValue("$titulo", libro.NombreLibro);
        command.Parameters.AddWithValue("$autor", libro.NombreAutor);
        command.Parameters.AddWithValue("$anio", DateTime.Now.Year);
        command.Parameters.AddWithValue("$disponible", libro.Disponible ? 1 : 0);

        try
        {
            return Convert.ToInt64(command.ExecuteScalar());
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            throw new DatosDuplicadosException("Ya existe un libro con ese ISBN.");
        }
    }

    public IReadOnlyList<Libro> ObtenerTodos()
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            SELECT id, titulo, autor, disponible
            FROM libros
            ORDER BY id;
        ";

        List<Libro> libros = new List<Libro>();
        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            libros.Add(MapearLibro(reader));
        }
        return libros;
    }

    public Libro? ObtenerPorId(long id)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            SELECT id, titulo, autor, disponible
            FROM libros
            WHERE id = $id;
        ";
        command.Parameters.AddWithValue("$id", id);

        using SqliteDataReader reader = command.ExecuteReader();
        if (reader.Read())
        {
            return MapearLibro(reader);
        }
        return null;
    }

    public bool Actualizar(Libro libro)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            UPDATE libros
            SET titulo = $titulo, autor = $autor
            WHERE id = $id;
        ";
        command.Parameters.AddWithValue("$titulo", libro.NombreLibro);
        command.Parameters.AddWithValue("$autor", libro.NombreAutor);
        command.Parameters.AddWithValue("$id", libro.Id);

        return command.ExecuteNonQuery() > 0;
    }

    public bool Eliminar(long id)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            DELETE FROM libros
            WHERE id = $id
              AND disponible = 1
              AND NOT EXISTS (SELECT 1 FROM prestamos WHERE libro_id = $id);
        ";
        command.Parameters.AddWithValue("$id", id);

        return command.ExecuteNonQuery() > 0;
    }

    public int ContarLibros()
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = "SELECT COUNT(*) FROM libros;";
        return Convert.ToInt32(command.ExecuteScalar());
    }

    private static Libro MapearLibro(SqliteDataReader reader)
    {
        Libro libro = new Libro(
            Convert.ToInt32(reader["id"]),
            reader["autor"].ToString() ?? string.Empty,
            reader["titulo"].ToString() ?? string.Empty);
        libro.Disponible = Convert.ToInt32(reader["disponible"]) == 1;
        return libro;
    }
}

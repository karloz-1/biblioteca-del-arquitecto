using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly Database _database;

    public UsuarioRepository(Database database)
    {
        _database = database;
    }

    public long Crear(Usuario usuario)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            INSERT INTO usuarios (documento, nombre, edad, activo)
            VALUES ($documento, $nombre, $edad, $activo)
            RETURNING id;
        ";
        command.Parameters.AddWithValue("$documento", usuario.Documento);
        command.Parameters.AddWithValue("$nombre", NombreCompleto(usuario));
        command.Parameters.AddWithValue("$edad", usuario.EdadUsuario);
        command.Parameters.AddWithValue("$activo", usuario.Activo ? 1 : 0);

        try
        {
            return Convert.ToInt64(command.ExecuteScalar());
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            throw new DatosDuplicadosException("Ya existe un usuario con ese documento.");
        }
    }

    public IReadOnlyList<Usuario> ObtenerTodos()
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            SELECT documento, nombre, edad, activo
            FROM usuarios
            ORDER BY id;
        ";

        List<Usuario> usuarios = new List<Usuario>();
        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            usuarios.Add(MapearUsuario(reader));
        }
        return usuarios;
    }

    public Usuario? ObtenerPorId(long id)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            SELECT documento, nombre, edad, activo
            FROM usuarios
            WHERE documento = $documento;
        ";
        command.Parameters.AddWithValue("$documento", id);

        using SqliteDataReader reader = command.ExecuteReader();
        if (reader.Read())
        {
            return MapearUsuario(reader);
        }
        return null;
    }

    public bool Actualizar(Usuario usuario)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            UPDATE usuarios
            SET nombre = $nombre, edad = $edad, activo = $activo
            WHERE documento = $documento;
        ";
        command.Parameters.AddWithValue("$nombre", NombreCompleto(usuario));
        command.Parameters.AddWithValue("$edad", usuario.EdadUsuario);
        command.Parameters.AddWithValue("$activo", usuario.Activo ? 1 : 0);
        command.Parameters.AddWithValue("$documento", usuario.Documento);

        return command.ExecuteNonQuery() > 0;
    }

    public bool Eliminar(long id)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            DELETE FROM usuarios
            WHERE documento = $documento
              AND activo = 0
              AND NOT EXISTS (
                  SELECT 1 FROM prestamos
                  WHERE usuario_id = (SELECT id FROM usuarios WHERE documento = $documento)
              );
        ";
        command.Parameters.AddWithValue("$documento", id);

        return command.ExecuteNonQuery() > 0;
    }

    private static string NombreCompleto(Usuario usuario)
    {
        return $"{usuario.NombreUsuario} {usuario.ApellidoUsuario}".Trim();
    }

    private static Usuario MapearUsuario(SqliteDataReader reader)
    {
        string nombreCompleto = reader["nombre"].ToString() ?? string.Empty;
        string[] partes = nombreCompleto.Split(new char[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
        string nombre = partes.Length > 0 ? partes[0] : string.Empty;
        string apellido = partes.Length > 1 ? partes[1] : string.Empty;

        Usuario usuario = new Usuario(
            Convert.ToInt32(reader["documento"]),
            nombre,
            apellido,
            Convert.ToByte(reader["edad"]));
        usuario.Activo = Convert.ToInt32(reader["activo"]) == 1;
        return usuario;
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Data.Sqlite;

public class PrestamoRepository : IPrestamoRepository
{
    private readonly Database _database;

    public PrestamoRepository(Database database)
    {
        _database = database;
    }

    public long Crear(Prestamo prestamo)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            INSERT INTO prestamos (
                libro_id, usuario_id, nombre_apellido,
                fecha_prestamo, fecha_limite, fecha_devolucion, estado
            )
            VALUES (
                NULL, NULL, $nombre_apellido,
                $fecha_prestamo, $fecha_limite, NULL, $estado
            )
            RETURNING id;
        ";
        AgregarParametrosComunes(command, prestamo);

        return Convert.ToInt64(command.ExecuteScalar());
    }

    public long Crear(Prestamo prestamo, int libroId, int documento)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteTransaction transaction = connection.BeginTransaction();
        try
        {
            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"
                INSERT INTO prestamos (
                    libro_id, usuario_id, nombre_apellido,
                    fecha_prestamo, fecha_limite, fecha_devolucion, estado
                )
                VALUES (
                    $libro_id,
                    (SELECT id FROM usuarios WHERE documento = $documento),
                    $nombre_apellido,
                    $fecha_prestamo,
                    $fecha_limite,
                    NULL,
                    $estado
                )
                RETURNING id;
            ";
            command.Parameters.AddWithValue("$libro_id", libroId);
            command.Parameters.AddWithValue("$documento", documento);
            AgregarParametrosComunes(command, prestamo);

            long id = Convert.ToInt64(command.ExecuteScalar());

            using SqliteCommand updateCommand = connection.CreateCommand();
            updateCommand.Transaction = transaction;
            updateCommand.CommandText = @"
                UPDATE libros
                SET disponible = 0
                WHERE id = $libro_id AND disponible = 1;
            ";
            updateCommand.Parameters.AddWithValue("$libro_id", libroId);

            if (updateCommand.ExecuteNonQuery() == 0)
            {
                throw new LibroNoDisponibleException("El libro ya no está disponible.");
            }

            transaction.Commit();
            return id;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public IReadOnlyList<Prestamo> ObtenerTodos()
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            SELECT id, nombre_apellido, estado, fecha_prestamo, fecha_limite, fecha_devolucion
            FROM prestamos
            ORDER BY id;
        ";

        List<Prestamo> prestamos = new List<Prestamo>();
        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            prestamos.Add(MapearPrestamo(reader));
        }
        return prestamos;
    }

    public Prestamo? ObtenerPorId(long id)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            SELECT id, nombre_apellido, estado, fecha_prestamo, fecha_limite, fecha_devolucion
            FROM prestamos
            WHERE id = $id;
        ";
        command.Parameters.AddWithValue("$id", id);

        using SqliteDataReader reader = command.ExecuteReader();
        if (reader.Read())
        {
            return MapearPrestamo(reader);
        }
        return null;
    }

    public bool Actualizar(Prestamo prestamo)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            UPDATE prestamos
            SET nombre_apellido = $nombre_apellido,
                estado = $estado,
                fecha_devolucion = $fecha_devolucion
            WHERE id = $id;
        ";
        command.Parameters.AddWithValue("$nombre_apellido", prestamo.NombreApellido);
        command.Parameters.AddWithValue("$estado", prestamo.Estado.ToString());
        command.Parameters.AddWithValue(
            "$fecha_devolucion",
            prestamo.FechaDevolucion.HasValue
                ? FechaTexto(prestamo.FechaDevolucion.Value)
                : DBNull.Value);
        command.Parameters.AddWithValue("$id", prestamo.Id);

        return command.ExecuteNonQuery() > 0;
    }

    public bool RegistrarDevolucion(int id)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteTransaction transaction = connection.BeginTransaction();
        try
        {
            int? libroId = null;
            using (SqliteCommand selectCommand = connection.CreateCommand())
            {
                selectCommand.Transaction = transaction;
                selectCommand.CommandText = @"
                    SELECT libro_id
                    FROM prestamos
                    WHERE id = $id AND estado <> 'Devuelto';
                ";
                selectCommand.Parameters.AddWithValue("$id", id);

                using SqliteDataReader reader = selectCommand.ExecuteReader();
                if (!reader.Read())
                {
                    transaction.Rollback();
                    return false;
                }
                if (reader["libro_id"] != DBNull.Value)
                {
                    libroId = Convert.ToInt32(reader["libro_id"]);
                }
            }

            using SqliteCommand updatePrestamo = connection.CreateCommand();
            updatePrestamo.Transaction = transaction;
            updatePrestamo.CommandText = @"
                UPDATE prestamos
                SET estado = 'Devuelto', fecha_devolucion = $fecha_devolucion
                WHERE id = $id AND estado <> 'Devuelto';
            ";
            updatePrestamo.Parameters.AddWithValue("$fecha_devolucion", FechaTexto(DateTime.Now));
            updatePrestamo.Parameters.AddWithValue("$id", id);

            if (updatePrestamo.ExecuteNonQuery() == 0)
            {
                transaction.Rollback();
                return false;
            }

            if (libroId.HasValue)
            {
                using SqliteCommand updateLibro = connection.CreateCommand();
                updateLibro.Transaction = transaction;
                updateLibro.CommandText = @"
                    UPDATE libros
                    SET disponible = 1
                    WHERE id = $libro_id;
                ";
                updateLibro.Parameters.AddWithValue("$libro_id", libroId.Value);
                updateLibro.ExecuteNonQuery();
            }

            transaction.Commit();
            return true;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public bool Eliminar(long id)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            DELETE FROM prestamos
            WHERE id = $id AND estado <> 'Activo';
        ";
        command.Parameters.AddWithValue("$id", id);

        return command.ExecuteNonQuery() > 0;
    }

    public int ContarActivos()
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            SELECT COUNT(*) FROM prestamos
            WHERE estado = 'Activo' AND datetime(fecha_limite) >= datetime('now');
        ";
        return Convert.ToInt32(command.ExecuteScalar());
    }

    private static void AgregarParametrosComunes(SqliteCommand command, Prestamo prestamo)
    {
        command.Parameters.AddWithValue("$nombre_apellido", prestamo.NombreApellido);
        command.Parameters.AddWithValue("$fecha_prestamo", FechaTexto(prestamo.FechaPrestamo));
        command.Parameters.AddWithValue("$fecha_limite", FechaTexto(prestamo.FechaVencimiento));
        command.Parameters.AddWithValue("$estado", prestamo.Estado.ToString());
    }

    private static string FechaTexto(DateTime fecha)
    {
        return fecha.ToString("o", CultureInfo.InvariantCulture);
    }

    private static DateTime? LeerFecha(SqliteDataReader reader, string columna)
    {
        object valor = reader[columna];
        string texto = valor.ToString() ?? string.Empty;
        if (valor == DBNull.Value || string.IsNullOrWhiteSpace(texto))
        {
            return null;
        }
        return DateTime.Parse(texto, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
    }

    private static Prestamo MapearPrestamo(SqliteDataReader reader)
    {
        Prestamo prestamo = new Prestamo(
            Convert.ToInt32(reader["id"]),
            reader["nombre_apellido"].ToString() ?? string.Empty,
            LeerFecha(reader, "fecha_prestamo") ?? DateTime.Now,
            LeerFecha(reader, "fecha_limite") ?? DateTime.Now);

        prestamo.Estado = Enum.Parse<EstadoPrestamo>(reader["estado"].ToString() ?? "Activo");
        prestamo.FechaDevolucion = LeerFecha(reader, "fecha_devolucion");
        return prestamo;
    }
}

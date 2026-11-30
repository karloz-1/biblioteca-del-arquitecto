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

using System.Collections.Generic;

public interface IPrestamoRepository
{
    long Crear(Prestamo prestamo);
    long Crear(Prestamo prestamo, int libroId, int documento);
    IReadOnlyList<Prestamo> ObtenerTodos();
    Prestamo? ObtenerPorId(long id);
    bool Actualizar(Prestamo prestamo);
    bool RegistrarDevolucion(int id);
    bool Eliminar(long id);
    int ContarActivos();
}

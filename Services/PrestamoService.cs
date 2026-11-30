using System;
using System.Collections.Generic;
using System.Linq;

public class PrestamoService
{
    private readonly IPrestamoRepository _repositorio;
    private readonly ILibroRepository _libros;
    private readonly IUsuarioRepository _usuarios;

    public PrestamoService(IPrestamoRepository repositorio, ILibroRepository libros, IUsuarioRepository usuarios)
    {
        _repositorio = repositorio;
        _libros = libros;
        _usuarios = usuarios;
    }

    public Prestamo RegistrarPrestamo(int libroId, int documento, int dias)
    {
        if (dias <= 0)
        {
            throw new DatosInvalidosException("Los días del préstamo deben ser mayores que cero.");
        }

        Libro? libro = _libros.ObtenerPorId(libroId);
        if (libro == null)
        {
            throw new DatosInvalidosException("No existe un libro con ese ID.");
        }
        if (!libro.Disponible)
        {
            throw new LibroNoDisponibleException("El libro seleccionado no está disponible.");
        }

        Usuario? usuario = _usuarios.ObtenerPorId(documento);
        if (usuario == null)
        {
            throw new DatosInvalidosException("No existe un usuario con ese documento.");
        }
        if (!usuario.Activo)
        {
            throw new UsuarioInactivoException("El usuario seleccionado no está activo.");
        }

        Prestamo prestamo = new Prestamo(
            $"{usuario.NombreUsuario} {usuario.ApellidoUsuario}".Trim(),
            DateTime.Now,
            DateTime.Now.AddDays(dias));

        prestamo.Id = (int)_repositorio.Crear(prestamo);
        return prestamo;
    }

    public bool RegistrarDevolucion(int id)
    {
        Prestamo? prestamo = BuscarPorId(id);
        if (prestamo == null)
        {
            return false;
        }
        if (prestamo.Estado == EstadoPrestamo.Devuelto)
        {
            throw new PrestamoNoCerradoException("El préstamo ya está cerrado.");
        }

        prestamo.Estado = EstadoPrestamo.Devuelto;
        prestamo.FechaDevolucion = DateTime.Now;
        return _repositorio.Actualizar(prestamo);
    }

    public bool EliminarPrestamo(int id)
    {
        Prestamo? prestamo = BuscarPorId(id);
        if (prestamo == null)
        {
            return false;
        }
        if (prestamo.Estado == EstadoPrestamo.Activo)
        {
            throw new PrestamoNoCerradoException("No se puede eliminar un préstamo activo.");
        }
        return _repositorio.Eliminar(id);
    }

    public IReadOnlyList<Prestamo> ObtenerTodos()
    {
        return _repositorio.ObtenerTodos();
    }

    public List<Prestamo> ObtenerActivos()
    {
        return ObtenerTodos()
            .Where(prestamo => prestamo.Estado == EstadoPrestamo.Activo && !prestamo.EstaVencido())
            .ToList();
    }

    public List<Prestamo> ObtenerVencidos()
    {
        return ObtenerTodos()
            .Where(prestamo =>
                prestamo.Estado == EstadoPrestamo.Vencido ||
                (prestamo.Estado == EstadoPrestamo.Activo && prestamo.EstaVencido()))
            .ToList();
    }

    public List<Prestamo> ObtenerDevueltos()
    {
        return ObtenerTodos()
            .Where(prestamo => prestamo.Estado == EstadoPrestamo.Devuelto)
            .ToList();
    }

    public Prestamo? BuscarPorId(int id)
    {
        return _repositorio.ObtenerPorId(id);
    }

    public List<Prestamo> BuscarPorEstado(EstadoPrestamo estado)
    {
        return ObtenerTodos()
            .Where(prestamo => prestamo.Estado == estado)
            .ToList();
    }

    public List<Prestamo> ObtenerOrdenadosPorFechaLimite()
    {
        return ObtenerTodos()
            .OrderBy(prestamo => prestamo.FechaVencimiento)
            .ToList();
    }

    public int TotalPrestamos()
    {
        return ObtenerTodos().Count;
    }

    public int PrestamosActivos()
    {
        return _repositorio.ContarActivos();
    }

    public int PrestamosVencidos()
    {
        return ObtenerVencidos().Count;
    }

    public int PrestamosDevueltos()
    {
        return ObtenerDevueltos().Count;
    }

    public double PromedioDiasPrestamo()
    {
        IReadOnlyList<Prestamo> prestamos = ObtenerTodos();
        if (prestamos.Count == 0)
        {
            return 0;
        }
        return prestamos.Average(prestamo => prestamo.DiasTranscurridos());
    }
}

using System;
using System.Collections.Generic;
using System.Linq;

public class LibroService
{
    private readonly ILibroRepository _repositorio;

    public LibroService(ILibroRepository repositorio)
    {
        _repositorio = repositorio;
    }

    public long CrearLibro(Libro libro)
    {
        ValidarTexto(libro.NombreLibro, "El título");
        ValidarTexto(libro.NombreAutor, "El autor");
        return _repositorio.Crear(libro);
    }

    public bool ActualizarLibro(int id, string titulo, string autor)
    {
        ValidarTexto(titulo, "El título");
        ValidarTexto(autor, "El autor");

        Libro? libro = BuscarPorId(id);
        if (libro == null)
        {
            return false;
        }

        libro.NombreLibro = titulo;
        libro.NombreAutor = autor;
        return _repositorio.Actualizar(libro);
    }

    public bool EliminarLibro(int id)
    {
        Libro? libro = BuscarPorId(id);
        if (libro == null)
        {
            return false;
        }
        if (!libro.Disponible)
        {
            throw new LibroNoDisponibleException("No se puede eliminar un libro que está prestado.");
        }
        return _repositorio.Eliminar(id);
    }

    public IReadOnlyList<Libro> ObtenerTodos()
    {
        return _repositorio.ObtenerTodos();
    }

    public List<Libro> ObtenerDisponibles()
    {
        return ObtenerTodos().Where(libro => libro.Disponible).ToList();
    }

    public List<Libro> ObtenerPrestados()
    {
        return ObtenerTodos().Where(libro => !libro.Disponible).ToList();
    }

    public Libro? BuscarPorId(int id)
    {
        return _repositorio.ObtenerPorId(id);
    }

    public Libro? BuscarPorIsbn(int isbn)
    {
        return BuscarPorId(isbn);
    }

    public List<Libro> BuscarPorTitulo(string titulo)
    {
        return ObtenerTodos()
            .Where(libro => libro.NombreLibro.IndexOf(titulo, StringComparison.OrdinalIgnoreCase) >= 0)
            .ToList();
    }

    public List<Libro> BuscarPorAutor(string autor)
    {
        return ObtenerTodos()
            .Where(libro => libro.NombreAutor.IndexOf(autor, StringComparison.OrdinalIgnoreCase) >= 0)
            .ToList();
    }

    public List<Libro> ObtenerOrdenadosPorTitulo()
    {
        return ObtenerTodos()
            .OrderBy(libro => libro.NombreLibro, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public int TotalLibros()
    {
        return _repositorio.ContarLibros();
    }

    public int LibrosDisponibles()
    {
        return ObtenerDisponibles().Count;
    }

    public int LibrosPrestados()
    {
        return ObtenerPrestados().Count;
    }

    private static void ValidarTexto(string valor, string nombreCampo)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new DatosInvalidosException($"{nombreCampo} no puede estar vacío.");
        }
    }
}

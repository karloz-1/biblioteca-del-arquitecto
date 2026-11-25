using System;
using System.Collections.Generic;

public class LibroService
{
    private List<Libro> libros = new List<Libro>();

    public void AgregarLibro(Libro libro)
    {
        libros.Add(libro);
    }

    public bool EliminarLibro(int id)
    {
        Libro? libro = BuscarPorId(id);
        if (libro == null || !libro.Disponible)
        {
            return false;
        }
        return libros.Remove(libro);
    }

    public List<Libro> ObtenerTodos()
    {
        return new List<Libro>(libros);
    }

    public List<Libro> ObtenerDisponibles()
    {
        List<Libro> resultado = new List<Libro>();
        foreach (Libro libro in libros)
        {
            if (libro.Disponible)
            {
                resultado.Add(libro);
            }
        }
        return resultado;
    }

    public List<Libro> ObtenerPrestados()
    {
        List<Libro> resultado = new List<Libro>();
        foreach (Libro libro in libros)
        {
            if (!libro.Disponible)
            {
                resultado.Add(libro);
            }
        }
        return resultado;
    }

    public Libro? BuscarPorId(int id)
    {
        foreach (Libro libro in libros)
        {
            if (libro.Id == id)
            {
                return libro;
            }
        }
        return null;
    }

    public Libro? BuscarPorIsbn(int isbn)
    {
        return BuscarPorId(isbn);
    }

    public List<Libro> BuscarPorTitulo(string titulo)
    {
        List<Libro> resultado = new List<Libro>();
        foreach (Libro libro in libros)
        {
            if (libro.NombreLibro.IndexOf(titulo, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                resultado.Add(libro);
            }
        }
        return resultado;
    }

    public List<Libro> BuscarPorAutor(string autor)
    {
        List<Libro> resultado = new List<Libro>();
        foreach (Libro libro in libros)
        {
            if (libro.NombreAutor.IndexOf(autor, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                resultado.Add(libro);
            }
        }
        return resultado;
    }

    public List<Libro> ObtenerOrdenadosPorTitulo()
    {
        List<Libro> ordenados = ObtenerTodos();
        ordenados.Sort((a, b) => string.Compare(a.NombreLibro, b.NombreLibro, StringComparison.OrdinalIgnoreCase));
        return ordenados;
    }

    public int TotalLibros()
    {
        return libros.Count;
    }

    public int LibrosDisponibles()
    {
        return ObtenerDisponibles().Count;
    }

    public int LibrosPrestados()
    {
        return ObtenerPrestados().Count;
    }
}

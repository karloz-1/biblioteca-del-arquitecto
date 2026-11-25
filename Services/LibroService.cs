using System;
using System.Collections.Generic;

public class LibroService
{
    private List<Libro> libros = new List<Libro>();

    public void AgregarLibro(Libro libro)
    {
        libros.Add(libro);
    }

    public List<Libro> ObtenerTodos()
    {
        return new List<Libro>(libros);
    }
}

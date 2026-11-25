using System;
using System.Collections.Generic;

public class PrestamoService
{
    private List<Prestamo> prestamos = new List<Prestamo>();

    public void AgregarPrestamo(Prestamo prestamo)
    {
        prestamos.Add(prestamo);
    }

    public List<Prestamo> ObtenerTodos()
    {
        return new List<Prestamo>(prestamos);
    }
}

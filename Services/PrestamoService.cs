using System;
using System.Collections.Generic;

public class PrestamoService
{
    private List<Prestamo> prestamos = new List<Prestamo>();

    public void AgregarPrestamo(Prestamo prestamo)
    {
        prestamos.Add(prestamo);
    }

    public bool EliminarPrestamo(int id)
    {
        Prestamo? prestamo = BuscarPorId(id);
        if (prestamo == null || prestamo.Estado == EstadoPrestamo.Activo)
        {
            return false;
        }
        return prestamos.Remove(prestamo);
    }

    public List<Prestamo> ObtenerTodos()
    {
        return new List<Prestamo>(prestamos);
    }

    public List<Prestamo> ObtenerActivos()
    {
        List<Prestamo> resultado = new List<Prestamo>();
        foreach (Prestamo prestamo in prestamos)
        {
            if (prestamo.Estado == EstadoPrestamo.Activo && !prestamo.EstaVencido())
            {
                resultado.Add(prestamo);
            }
        }
        return resultado;
    }

    public List<Prestamo> ObtenerVencidos()
    {
        List<Prestamo> resultado = new List<Prestamo>();
        foreach (Prestamo prestamo in prestamos)
        {
            if (prestamo.Estado == EstadoPrestamo.Vencido ||
                (prestamo.Estado == EstadoPrestamo.Activo && prestamo.EstaVencido()))
            {
                resultado.Add(prestamo);
            }
        }
        return resultado;
    }

    public List<Prestamo> ObtenerDevueltos()
    {
        List<Prestamo> resultado = new List<Prestamo>();
        foreach (Prestamo prestamo in prestamos)
        {
            if (prestamo.Estado == EstadoPrestamo.Devuelto)
            {
                resultado.Add(prestamo);
            }
        }
        return resultado;
    }

    public Prestamo? BuscarPorId(int id)
    {
        foreach (Prestamo prestamo in prestamos)
        {
            if (prestamo.Id == id)
            {
                return prestamo;
            }
        }
        return null;
    }

    public List<Prestamo> BuscarPorEstado(EstadoPrestamo estado)
    {
        List<Prestamo> resultado = new List<Prestamo>();
        foreach (Prestamo prestamo in prestamos)
        {
            if (prestamo.Estado == estado)
            {
                resultado.Add(prestamo);
            }
        }
        return resultado;
    }

    public List<Prestamo> ObtenerOrdenadosPorFechaLimite()
    {
        List<Prestamo> ordenados = ObtenerTodos();
        ordenados.Sort((a, b) => DateTime.Compare(a.FechaVencimiento, b.FechaVencimiento));
        return ordenados;
    }

    public int TotalPrestamos()
    {
        return prestamos.Count;
    }

    public int PrestamosActivos()
    {
        return ObtenerActivos().Count;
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
        if (prestamos.Count == 0)
        {
            return 0;
        }

        int totalDias = 0;
        foreach (Prestamo prestamo in prestamos)
        {
            totalDias += prestamo.DiasTranscurridos();
        }
        return (double)totalDias / prestamos.Count;
    }
}

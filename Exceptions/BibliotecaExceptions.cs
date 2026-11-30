using System;

public class DatosDuplicadosException : Exception
{
    public DatosDuplicadosException(string message) : base(message)
    {
    }
}

public class DatosInvalidosException : Exception
{
    public DatosInvalidosException(string message) : base(message)
    {
    }
}

public class LibroNoDisponibleException : Exception
{
    public LibroNoDisponibleException(string message) : base(message)
    {
    }
}

public class UsuarioInactivoException : Exception
{
    public UsuarioInactivoException(string message) : base(message)
    {
    }
}

public class PrestamoNoCerradoException : Exception
{
    public PrestamoNoCerradoException(string message) : base(message)
    {
    }
}

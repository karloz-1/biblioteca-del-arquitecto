using System;
using System.Collections.Generic;
using System.Linq;

public class UsuarioService
{
    private readonly IUsuarioRepository _repositorio;

    public UsuarioService(IUsuarioRepository repositorio)
    {
        _repositorio = repositorio;
    }

    public long CrearUsuario(Usuario usuario)
    {
        if (usuario.Documento <= 0)
        {
            throw new DatosInvalidosException("El documento debe ser mayor que cero.");
        }
        ValidarTexto(usuario.NombreUsuario, "El nombre");
        ValidarTexto(usuario.ApellidoUsuario, "El apellido");
        if (usuario.EdadUsuario > 120)
        {
            throw new DatosInvalidosException("La edad no es válida.");
        }
        return _repositorio.Crear(usuario);
    }

    public bool ActualizarUsuario(Usuario usuario)
    {
        ValidarTexto(usuario.NombreUsuario, "El nombre");
        ValidarTexto(usuario.ApellidoUsuario, "El apellido");
        return _repositorio.Actualizar(usuario);
    }

    public bool CambiarEstadoUsuario(int documento, bool activo)
    {
        Usuario? usuario = BuscarPorDocumento(documento);
        if (usuario == null)
        {
            return false;
        }
        usuario.Activo = activo;
        return _repositorio.Actualizar(usuario);
    }

    public bool EliminarUsuario(int documento)
    {
        Usuario? usuario = BuscarPorDocumento(documento);
        if (usuario == null)
        {
            return false;
        }
        if (usuario.Activo)
        {
            throw new DatosInvalidosException("No se puede eliminar un usuario activo.");
        }
        return _repositorio.Eliminar(documento);
    }

    public IReadOnlyList<Usuario> ObtenerTodos()
    {
        return _repositorio.ObtenerTodos();
    }

    public List<Usuario> ObtenerActivos()
    {
        return ObtenerTodos().Where(usuario => usuario.Activo).ToList();
    }

    public List<Usuario> ObtenerInactivos()
    {
        return ObtenerTodos().Where(usuario => !usuario.Activo).ToList();
    }

    public Usuario? BuscarPorDocumento(int documento)
    {
        return _repositorio.ObtenerPorId(documento);
    }

    public List<Usuario> BuscarPorNombre(string nombre)
    {
        return ObtenerTodos()
            .Where(usuario =>
                usuario.NombreUsuario.IndexOf(nombre, StringComparison.OrdinalIgnoreCase) >= 0 ||
                usuario.ApellidoUsuario.IndexOf(nombre, StringComparison.OrdinalIgnoreCase) >= 0)
            .ToList();
    }

    public List<Usuario> ObtenerOrdenadosPorNombre()
    {
        return ObtenerTodos()
            .OrderBy(usuario => usuario.NombreUsuario, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public int TotalUsuarios()
    {
        return ObtenerTodos().Count;
    }

    public int UsuariosActivos()
    {
        return ObtenerActivos().Count;
    }

    public int UsuariosInactivos()
    {
        return ObtenerInactivos().Count;
    }

    private static void ValidarTexto(string valor, string nombreCampo)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new DatosInvalidosException($"{nombreCampo} no puede estar vacío.");
        }
    }
}

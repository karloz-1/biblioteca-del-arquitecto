using System;
using System.Collections.Generic;

public class UsuarioService
{
    private List<Usuario> usuarios = new List<Usuario>();

    public void AgregarUsuario(Usuario usuario)
    {
        usuarios.Add(usuario);
    }

    public bool EliminarUsuario(int documento)
    {
        Usuario? usuario = BuscarPorDocumento(documento);
        if (usuario == null || usuario.Activo)
        {
            return false;
        }
        return usuarios.Remove(usuario);
    }

    public List<Usuario> ObtenerTodos()
    {
        return new List<Usuario>(usuarios);
    }

    public List<Usuario> ObtenerActivos()
    {
        List<Usuario> resultado = new List<Usuario>();
        foreach (Usuario usuario in usuarios)
        {
            if (usuario.Activo)
            {
                resultado.Add(usuario);
            }
        }
        return resultado;
    }

    public List<Usuario> ObtenerInactivos()
    {
        List<Usuario> resultado = new List<Usuario>();
        foreach (Usuario usuario in usuarios)
        {
            if (!usuario.Activo)
            {
                resultado.Add(usuario);
            }
        }
        return resultado;
    }

    public Usuario? BuscarPorDocumento(int documento)
    {
        foreach (Usuario usuario in usuarios)
        {
            if (usuario.Documento == documento)
            {
                return usuario;
            }
        }
        return null;
    }

    public List<Usuario> BuscarPorNombre(string nombre)
    {
        List<Usuario> resultado = new List<Usuario>();
        foreach (Usuario usuario in usuarios)
        {
            if (usuario.NombreUsuario.IndexOf(nombre, StringComparison.OrdinalIgnoreCase) >= 0 ||
                usuario.ApellidoUsuario.IndexOf(nombre, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                resultado.Add(usuario);
            }
        }
        return resultado;
    }

    public List<Usuario> ObtenerOrdenadosPorNombre()
    {
        List<Usuario> ordenados = ObtenerTodos();
        ordenados.Sort((a, b) => string.Compare(a.NombreUsuario, b.NombreUsuario, StringComparison.OrdinalIgnoreCase));
        return ordenados;
    }

    public int TotalUsuarios()
    {
        return usuarios.Count;
    }

    public int UsuariosActivos()
    {
        return ObtenerActivos().Count;
    }

    public int UsuariosInactivos()
    {
        return ObtenerInactivos().Count;
    }
}

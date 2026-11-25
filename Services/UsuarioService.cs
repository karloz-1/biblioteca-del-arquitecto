using System;
using System.Collections.Generic;

public class UsuarioService
{
    private List<Usuario> usuarios = new List<Usuario>();

    public void AgregarUsuario(Usuario usuario)
    {
        usuarios.Add(usuario);
    }

    public List<Usuario> ObtenerTodos()
    {
        return new List<Usuario>(usuarios);
    }
}

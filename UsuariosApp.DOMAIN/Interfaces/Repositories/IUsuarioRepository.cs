using System;
using System.Collections.Generic;
using System.Text;
using UsuariosApp.DOMAIN.Dtos;
using UsuariosApp.DOMAIN.Entities;

namespace UsuariosApp.DOMAIN.Interfaces.Repositories
{
    public interface IUsuarioRepository
    {
        public void AdicionarUsuario(Usuario usuario);
        public List<Usuario> ListarUsuarios();
    }
}

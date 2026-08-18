using System;
using System.Collections.Generic;
using System.Text;
using UsuariosApp.DOMAIN.Dtos;
using UsuariosApp.DOMAIN.Entities;

namespace UsuariosApp.DOMAIN.Interfaces.Services
{
    public interface IUsuarioService
    {

        public UsuarioResponse CriarUsuario(CriarUsuarioRequest request);

        public List<Usuario> ListarUsuarios();
    }
}

using FluentValidation;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using UsuariosApp.CONSOLE.Validations;
using UsuariosApp.DOMAIN.Dtos;
using UsuariosApp.DOMAIN.Entities;
using UsuariosApp.DOMAIN.Interfaces.Repositories;
using UsuariosApp.DOMAIN.Interfaces.Services;

namespace UsuariosApp.CONSOLE.Services
{
    public class UsuarioService : IUsuarioService
    {


        private readonly IUsuarioRepository _usuarioRepository;


        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public UsuarioResponse CriarUsuario(CriarUsuarioRequest request)
        {
            var usuario = new Usuario(nome: request.Nome, email: request.Email, senha: request.Senha);



            _usuarioRepository.AdicionarUsuario(usuario);
            return new UsuarioResponse(
                Mensagem: "Usuario criado com sucesso!",
                Id: usuario.Id,
                Nome: usuario.Nome,
                Email: usuario.Email,
                DataCriacao: usuario.DataCriacao
                );
        }

        public List<Usuario> ListarUsuarios()
        {
            throw new NotImplementedException();
        }
    }
}



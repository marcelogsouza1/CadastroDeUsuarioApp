using System;
using System.Collections.Generic;
using System.Text;

namespace UsuariosApp.DOMAIN.Dtos
{
    public record CriarUsuarioRequest(
        string Nome,
        string Email,
        string Senha
    );
}

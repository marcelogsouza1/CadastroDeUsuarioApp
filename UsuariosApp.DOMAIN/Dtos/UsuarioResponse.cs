using System;
using System.Collections.Generic;
using System.Text;

namespace UsuariosApp.DOMAIN.Dtos
{
    public record UsuarioResponse(
        string Mensagem,
        Guid Id,
        string Nome,
        string Email,
        DateTime DataCriacao
    );
}

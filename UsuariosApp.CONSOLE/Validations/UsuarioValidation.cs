using FluentValidation;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using UsuariosApp.DOMAIN.Dtos;
using UsuariosApp.DOMAIN.Entities;

namespace UsuariosApp.CONSOLE.Validations
{
    public class UsuarioValidation : AbstractValidator<Usuario>
    {
        

        public UsuarioValidation() { 
        
        
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("O nome é obrigatório.")
                .Length(2, 100).WithMessage("O nome deve ter entre 2 e 100 caracteres.");
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("O email é obrigatório.")
                .EmailAddress().WithMessage("O email deve ser válido.");
            RuleFor(x => x.Senha)
                .NotEmpty().WithMessage("A senha é obrigatória.")
                .MinimumLength(6).WithMessage("A senha deve ter no mínimo 6 caracteres.");


        }
        
    }
}

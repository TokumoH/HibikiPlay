using FluentValidation;
using HibikiDomain;

namespace HibikiServices.Validators
{
    public class UsuarioValidator : AbstractValidator<Usuario>
    {
        public UsuarioValidator()
        {
            RuleFor(u => u.nome)
                .NotEmpty().WithMessage("Informe o nome.")
                .MaximumLength(250).WithMessage("O nome deve ter no máximo 250 caracteres.");

            RuleFor(u => u.email)
                .NotEmpty().WithMessage("Informe o e-mail.")
                .EmailAddress().WithMessage("E-mail inválido.")
                .MaximumLength(250).WithMessage("O e-mail deve ter no máximo 250 caracteres.");

            RuleFor(u => u.senha)
                .NotEmpty().WithMessage("Informe a senha.")
                .MinimumLength(8).WithMessage("A senha deve ter no mínimo 8 caracteres.")
                .MaximumLength(250).WithMessage("A senha deve ter no máximo 250 caracteres.");
        }
    }
}
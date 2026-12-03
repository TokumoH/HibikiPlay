using FluentValidation;
using HibikiDomain;

namespace HibikiServices.Validators
{
    public class ArtistaValidator : AbstractValidator<Artista>
    {
        public ArtistaValidator()
        {
            RuleFor(a => a.nome)
                .NotEmpty().WithMessage("Informe o nome do artista.")
                .MaximumLength(250).WithMessage("O nome deve ter no máximo 250 caracteres.");
        }
    }
}
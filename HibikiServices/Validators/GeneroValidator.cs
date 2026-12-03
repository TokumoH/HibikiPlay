using FluentValidation;
using HibikiDomain;

namespace HibikiServices.Validators
{
    public class GeneroValidator : AbstractValidator<Genero>
    {
        public GeneroValidator()
        {
            RuleFor(g => g.nome)
                .NotEmpty().WithMessage("Informe o nome do gênero.")
                .MaximumLength(250).WithMessage("O nome deve ter no máximo 250 caracteres.");
        }
    }
}
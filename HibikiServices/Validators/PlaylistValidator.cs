using FluentValidation;
using HibikiDomain;

namespace HibikiServices.Validators
{
    public class PlaylistValidator : AbstractValidator<Playlist>
    {
        public PlaylistValidator()
        {
            RuleFor(p => p.nome)
                .NotEmpty().WithMessage("Informe o nome da playlist.")
                .MaximumLength(250).WithMessage("O nome deve ter no máximo 250 caracteres.");

            RuleFor(p => p.cover)
                .Must(c => c is not null && c.IsAbsoluteUri)
                .WithMessage("Informe um endereço válido para a capa.");

            RuleFor(p => p.Users)
                .NotNull().WithMessage("A playlist precisa ter um usuário dono.");
        }
    }
}
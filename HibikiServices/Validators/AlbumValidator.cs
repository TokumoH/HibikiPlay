using FluentValidation;
using HibikiDomain;

namespace HibikiServices.Validators
{
    public class AlbumValidator : AbstractValidator<Album>
    {
        public AlbumValidator()
        {
            RuleFor(a => a.nome)
                .NotEmpty().WithMessage("Informe o nome do álbum.")
                .MaximumLength(250).WithMessage("O nome deve ter no máximo 250 caracteres.");

            RuleFor(a => a.cover)
                .Must(c => c is not null && c.IsAbsoluteUri)
                .WithMessage("Informe um endereço válido para a capa.");

            RuleFor(a => a.Artista)
                .NotNull().WithMessage("Informe o artista do álbum.");
        }
    }
}
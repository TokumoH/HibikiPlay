using FluentValidation;
using HibikiDomain;

namespace HibikiServices.Validators
{
    public class MusicaValidator : AbstractValidator<Musica>
    {
        public MusicaValidator()
        {
            RuleFor(m => m.nome)
                .NotEmpty().WithMessage("Informe o nome da música.")
                .MaximumLength(250).WithMessage("O nome deve ter no máximo 250 caracteres.");

            RuleFor(m => m.duracao)
                .GreaterThan(TimeSpan.Zero).WithMessage("A duração deve ser maior que zero.");

            RuleFor(m => m.arquivo)
               .Must(a => a is not null && a.IsAbsoluteUri)
               .When(m => m.data_lancamento <= DateTime.UtcNow)
               .WithMessage("Música já lançada precisa ter um arquivo válido.");

            RuleFor(m => m.arquivo)
               .Must(a => a!.IsAbsoluteUri)
               .When(m => m.arquivo is not null)
               .WithMessage("Endereço do arquivo inválido.");

            RuleFor(m => m.cover)
                .Must(c => c is null || c.IsAbsoluteUri)
                .WithMessage("Endereço da capa inválido.");


            RuleFor(m => m.Artista)
                .NotNull().WithMessage("Informe o artista da música.");
        }
    }
}
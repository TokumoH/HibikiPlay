using FluentValidation;
using HibikiDomain;
using HibikiDomain.Regras;

namespace HibikiServices.Validators
{
    public class ReproducaoValidator : AbstractValidator<Reproducao>
    {
        public ReproducaoValidator()
        {
            RuleFor(r => r.UsuarioId)
                .GreaterThan(0).WithMessage("Informe o usuário.");

            RuleFor(r => r.MusicaId)
                .GreaterThan(0).WithMessage("Informe a música.");

            RuleFor(r => r.data_hora)
                .NotEmpty().WithMessage("Informe a data e hora da reprodução.")
                .Must(d => d <= DateTime.UtcNow).WithMessage("A data da reprodução não pode estar no futuro.");
            RuleFor(r => r.Musica)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Informe a música.")
                .Must(MusicaLancamento.EstaLancada).WithMessage("Esta música ainda não está disponível.");
        }
    }
}
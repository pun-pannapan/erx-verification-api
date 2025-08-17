using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Okta.Commands.VerifySmsCommand
{
    internal class VerifySmsCommandValidator : AbstractValidator<VerifySmsCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<VerifySmsCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.InvestorId).NotEmpty();

            RuleFor(e => e.OktaId).NotEmpty();

            RuleFor(e => e.FactorId).NotEmpty();

            RuleFor(e => e.Token).NotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}

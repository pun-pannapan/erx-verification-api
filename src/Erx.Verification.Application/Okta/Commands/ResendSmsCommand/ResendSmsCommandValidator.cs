using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Okta.Commands.ResendSmsCommand
{
    internal class ResendSmsCommandValidator : AbstractValidator<ResendSmsCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<ResendSmsCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.OktaId).NotEmpty();

            RuleFor(e => e.FactorId).NotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}

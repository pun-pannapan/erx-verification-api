using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Webhook.Commands.RelayMatiCommand
{
    internal class RelayMatiCommandValidator : AbstractValidator<RelayMatiCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<RelayMatiCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}

using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Webhook.Commands.MatiCommand
{
    internal class MatiCommandValidator : AbstractValidator<MatiCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<MatiCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}

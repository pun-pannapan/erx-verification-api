using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Webhook.Commands.RPRequestCommand
{
    internal class RpRequestCommandValidator : AbstractValidator<RpRequestCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<RpRequestCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}

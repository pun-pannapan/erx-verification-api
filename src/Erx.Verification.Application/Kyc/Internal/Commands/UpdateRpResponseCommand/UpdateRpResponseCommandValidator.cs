using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateRpResponseCommand
{
    internal class UpdateRpResponseCommandValidator : AbstractValidator<UpdateRpResponseCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateRpResponseCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}

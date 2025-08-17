using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateRpCallBackResponseCommand
{
    internal class UpdateRpCallBackResponseCommandValidator : AbstractValidator<UpdateRpCallBackResponseCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateRpCallBackResponseCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}

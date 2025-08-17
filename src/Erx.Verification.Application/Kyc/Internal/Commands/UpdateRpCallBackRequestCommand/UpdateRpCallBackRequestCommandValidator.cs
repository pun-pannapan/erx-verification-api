using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateRpCallBackRequestCommand
{
    internal class UpdateRpCallBackRequestCommandValidator : AbstractValidator<UpdateRpCallBackRequestCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateRpCallBackRequestCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}

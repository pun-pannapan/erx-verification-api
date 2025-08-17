using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateRpRequestCommand
{
    internal class UpdateRpRequestCommandValidator : AbstractValidator<UpdateRpRequestCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateRpRequestCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}

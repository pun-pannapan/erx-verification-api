using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateNdidTermsCommand
{
    internal class UpdateNdidTermsCommandValidator : AbstractValidator<UpdateNdidTermsCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateNdidTermsCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.IsAcceptedNdidTermsAndConditions)
                .Must(e => e == true).Unless(e => e.IsCancelNdid != null && e.IsCancelNdid == true)
                .WithMessage("isAcceptTnC or isCancelRequest must be true");

            return base.ValidateAsync(context, cancellation);
        }
    }
}

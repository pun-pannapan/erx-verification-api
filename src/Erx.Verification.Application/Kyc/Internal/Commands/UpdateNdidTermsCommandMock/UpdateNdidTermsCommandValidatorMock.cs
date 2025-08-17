using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateNdidTermsCommandMock
{
    internal class UpdateNdidTermsCommandValidatorMock : AbstractValidator<UpdateNdidTermsCommandMock>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateNdidTermsCommandMock> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.IsAcceptedNdidTermsAndConditions)
                .Must(e => e == true).Unless(e => e.IsCancelNdid != null && e.IsCancelNdid == true)
                .WithMessage("isAcceptTnC or isCancelRequest must be true");

            return base.ValidateAsync(context, cancellation);
        }
    }
}

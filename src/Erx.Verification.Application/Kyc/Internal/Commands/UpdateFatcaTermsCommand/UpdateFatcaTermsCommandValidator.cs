using Erx.Verification.Application.PipelineBehaviors;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateFatcaTermsCommand
{
    internal class UpdateFatcaTermsCommandValidator : AbstractValidator<UpdateFatcaTermsCommand>
    {
        private readonly IValidator<UpdateKycApplicationRequest> _validator;

        public UpdateFatcaTermsCommandValidator(IValidator<UpdateKycApplicationRequest> validator)
        {
            _validator = validator;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateFatcaTermsCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e).SetValidator(_validator);

            RuleFor(e => e.IsAcceptedTermsAndConditions)
                .Must(e => true)
                .WithMessage("IsAcceptedTermsAndConditions must be true");

            return base.ValidateAsync(context, cancellation);
        }
    }
}

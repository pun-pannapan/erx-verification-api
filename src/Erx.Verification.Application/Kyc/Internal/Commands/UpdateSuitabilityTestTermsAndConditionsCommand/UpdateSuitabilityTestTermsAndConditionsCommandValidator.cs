using Erx.Verification.Application.PipelineBehaviors;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateSuitabilityTestTermsAndConditionsCommand
{
    internal class UpdateSuitabilityTestTermsAndConditionsCommandValidator : AbstractValidator<UpdateSuitabilityTestTermsAndConditionsCommand>
    {
        private readonly IValidator<UpdateKycApplicationRequest> _validator;

        public UpdateSuitabilityTestTermsAndConditionsCommandValidator(IValidator<UpdateKycApplicationRequest> validator)
        {
            _validator = validator;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateSuitabilityTestTermsAndConditionsCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e).SetValidator(_validator);

            RuleFor(e => e.IsAcceptedRisk).Must((e, s) => s);

            return base.ValidateAsync(context, cancellation);
        }
    }
}

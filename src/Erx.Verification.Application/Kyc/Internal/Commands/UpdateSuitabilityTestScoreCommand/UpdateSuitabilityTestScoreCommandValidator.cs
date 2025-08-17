using Erx.Verification.Application.PipelineBehaviors;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateSuitabilityTestScoreCommand
{
    internal class UpdateSuitabilityTestScoreCommandValidator : AbstractValidator<UpdateSuitabilityTestScoreCommand>
    {
        private readonly IValidator<UpdateKycApplicationRequest> _validator;

        public UpdateSuitabilityTestScoreCommandValidator(IValidator<UpdateKycApplicationRequest> validator)
        {
            _validator = validator;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateSuitabilityTestScoreCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e).SetValidator(_validator);

            return base.ValidateAsync(context, cancellation);
        }
    }
}

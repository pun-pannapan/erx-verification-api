using Erx.Verification.Application.PipelineBehaviors;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetSuitabilityTestScoreQuery
{
    internal class GetSuitabilityTestScoreQueryValidator : AbstractValidator<GetSuitabilityTestScoreQuery>
    {
        private readonly IValidator<KycApplicationRequest> _validator;

        public GetSuitabilityTestScoreQueryValidator(IValidator<KycApplicationRequest> validator)
        {
            _validator = validator;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetSuitabilityTestScoreQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e).SetValidator(_validator);

            return base.ValidateAsync(context, cancellation);
        }
    }
}

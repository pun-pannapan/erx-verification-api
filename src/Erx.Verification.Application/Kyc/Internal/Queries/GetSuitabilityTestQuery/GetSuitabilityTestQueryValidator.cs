using Erx.Verification.Application.PipelineBehaviors;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetSuitabilityTestQuery
{
    internal class GetSuitabilityTestQueryValidator : AbstractValidator<GetSuitabilityTestQuery>
    {
        private readonly IValidator<KycApplicationRequest> _validator;

        public GetSuitabilityTestQueryValidator(IValidator<KycApplicationRequest> validator)
        {
            _validator = validator;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetSuitabilityTestQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e).SetValidator(_validator);

            RuleFor(e => e.Number).Must((e, s) => s > 0);
            return base.ValidateAsync(context, cancellation);
        }
    }
}

using Erx.Verification.Application.PipelineBehaviors;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetSummaryQuery
{
    internal class GetSummaryQueryValidator : AbstractValidator<GetSummaryQuery>
    {
        private readonly IValidator<KycApplicationRequest> _validator;

        public GetSummaryQueryValidator(IValidator<KycApplicationRequest> validator)
        {
            _validator = validator;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetSummaryQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e).SetValidator(_validator);

            return base.ValidateAsync(context, cancellation);
        }
    }
}

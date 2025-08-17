using Erx.Verification.Application.PipelineBehaviors;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetTermsAndConditionsQuery
{
    internal class GetTermsAndConditionsQueryValidator : AbstractValidator<GetTermsAndConditionsQuery>
    {
        private readonly IValidator<KycApplicationRequest> _validator;

        public GetTermsAndConditionsQueryValidator(IValidator<KycApplicationRequest> validator)
        {
            _validator = validator;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetTermsAndConditionsQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e).SetValidator(_validator);

            return base.ValidateAsync(context, cancellation);
        }
    }
}

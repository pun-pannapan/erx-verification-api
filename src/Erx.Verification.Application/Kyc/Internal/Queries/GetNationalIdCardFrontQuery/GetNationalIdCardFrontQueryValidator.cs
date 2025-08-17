using Erx.Verification.Application.PipelineBehaviors;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetNationalIdCardFrontQuery
{
    internal class GetNationalIdCardFrontQueryValidator : AbstractValidator<GetNationalIdCardFrontQuery>
    {
        private readonly IValidator<KycApplicationRequest> _validator;

        public GetNationalIdCardFrontQueryValidator(IValidator<KycApplicationRequest> validator)
        {
            _validator = validator;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetNationalIdCardFrontQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e).SetValidator(_validator);

            return base.ValidateAsync(context, cancellation);
        }
    }
}

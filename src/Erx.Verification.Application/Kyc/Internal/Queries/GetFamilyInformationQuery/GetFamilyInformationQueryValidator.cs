using Erx.Verification.Application.PipelineBehaviors;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetFamilyInformationQuery
{
    internal class GetFamilyInformationQueryValidator : AbstractValidator<GetFamilyInformationQuery>
    {
        private readonly IValidator<KycApplicationRequest> _validator;

        public GetFamilyInformationQueryValidator(IValidator<KycApplicationRequest> validator)
        {
            _validator = validator;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetFamilyInformationQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e).SetValidator(_validator);

            return base.ValidateAsync(context, cancellation);
        }
    }
}

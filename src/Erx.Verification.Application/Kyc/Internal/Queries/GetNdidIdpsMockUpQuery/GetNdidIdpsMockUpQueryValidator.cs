using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetNdidIdpsMockUpQuery
{

    internal class GetNdidIdpsMockUpQueryValidator : AbstractValidator<GetNdidIdpsMockUpQuery>
    {
        public GetNdidIdpsMockUpQueryValidator()
        {
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetNdidIdpsMockUpQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}

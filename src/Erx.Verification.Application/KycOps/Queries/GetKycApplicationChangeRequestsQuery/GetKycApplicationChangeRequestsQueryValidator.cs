using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Queries.GetKycApplicationChangeRequestsQuery
{
    internal class GetKycApplicationChangeRequestsQueryValidator : AbstractValidator<GetKycApplicationChangeRequestsQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetKycApplicationChangeRequestsQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}

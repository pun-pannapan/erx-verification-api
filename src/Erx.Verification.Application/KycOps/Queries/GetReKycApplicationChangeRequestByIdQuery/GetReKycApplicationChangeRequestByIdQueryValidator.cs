using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Queries.GetReKycApplicationChangeRequestByIdQuery
{
    internal class GetReKycApplicationChangeRequestByIdQueryValidator : AbstractValidator<GetReKycApplicationChangeRequestByIdQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetReKycApplicationChangeRequestByIdQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}

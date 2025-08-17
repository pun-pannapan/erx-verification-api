using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Queries.GetKycApplicationChangeRequestByIdQuery
{
    internal class GetKycApplicationChangeRequestByIdQueryValidator : AbstractValidator<GetKycApplicationChangeRequestByIdQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetKycApplicationChangeRequestByIdQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}

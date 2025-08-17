using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Queries.GetKycApplicationByIdQuery
{
    internal class GetKycApplicationByIdQueryValidator : AbstractValidator<GetKycApplicationByIdQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetKycApplicationByIdQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}

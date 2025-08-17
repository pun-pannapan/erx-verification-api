using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetKycStatusQuery
{
    internal class GetKycStatusQueryValidator : AbstractValidator<GetKycStatusQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetKycStatusQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}

using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.PepList.Queries.GetPepListVerifyByNameQuery
{
    internal class GetPepListVerificationQueryValidator : AbstractValidator<GetPepListVerificationQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetPepListVerificationQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(m => m.Name).NotEmpty();
            return base.ValidateAsync(context, cancellation);
        }
    }
}

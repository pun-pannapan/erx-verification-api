using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Okta.Queries.IsUserVerifiedQuery
{
    internal class IsUserVerifiedQueryValidator : AbstractValidator<IsUserVerifiedQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<IsUserVerifiedQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.OktaId).NotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}

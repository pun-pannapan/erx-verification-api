using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using FluentValidation.Results;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetInvestorEmailListQuery
{
    internal class GetInvestorEmailListQueryValidator : AbstractValidator<GetInvestorEmailListQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetInvestorEmailListQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(x => x.Emails)
               .Cascade(CascadeMode.Stop)
               .NotEmpty();

            RuleForEach(x => x.Emails)
               .Cascade(CascadeMode.Stop)
               .EmailAddress()
               .NotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}

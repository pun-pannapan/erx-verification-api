using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using FluentValidation.Results;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetActiveInvestorEmailQuery
{
    internal class GetActiveInvestorEmailQueryValidator : AbstractValidator<GetActiveInvestorEmailQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetActiveInvestorEmailQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}

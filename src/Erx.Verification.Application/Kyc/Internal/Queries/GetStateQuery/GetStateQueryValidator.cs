using System.Threading;
using System.Threading.Tasks;
using Erx.Verification.Application.ExtensionMethods;
using FluentValidation;
using FluentValidation.Results;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetStateQuery
{
    internal class GetStateQueryValidator : AbstractValidator<GetStateQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetStateQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.InvestorGuid)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MustValidInvestorId();

            RuleFor(e => e.InvestorId).NotEmpty();

            RuleFor(e => e.OktaId).NotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}

using FluentValidation;

namespace Erx.Verification.Application.Investors.Queries.GetVerificationStatusQuery
{
    internal class GetVerificationStatusQueryValidator : AbstractValidator<GetVerificationStatusQuery>
    {
        public GetVerificationStatusQueryValidator()
        {
            RuleFor(e => e.OktaId).NotEmpty();
            RuleFor(e => e.InvestorId)
                .NotEmpty()
                .WithMessage("Investor not found");
        }
    }
}

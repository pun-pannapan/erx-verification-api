using FluentValidation;

namespace Erx.Verification.Application.Mobile.Queries.GetLoyaltyProductQuery
{
    internal class GetLoyaltyProductQueryValidator : AbstractValidator<GetLoyaltyProductQuery>
    {
        public GetLoyaltyProductQueryValidator()
        {
            RuleFor(e => e.OktaId).NotEmpty();
            RuleFor(e => e.InvestorId)
                .NotEmpty()
                .WithMessage("Investor not found");
        }
    }
}

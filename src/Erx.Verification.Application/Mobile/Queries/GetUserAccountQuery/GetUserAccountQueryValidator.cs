using FluentValidation;

namespace Erx.Verification.Application.Mobile.Queries.GetUserAccountQuery
{
    internal class GetUserAccountQueryValidator : AbstractValidator<GetUserAccountQuery>
    {
        public GetUserAccountQueryValidator()
        {
            RuleFor(e => e.OktaId).NotEmpty();
            RuleFor(e => e.InvestorId)
                .NotEmpty()
                .WithMessage("Investor not found");
        }
    }
}

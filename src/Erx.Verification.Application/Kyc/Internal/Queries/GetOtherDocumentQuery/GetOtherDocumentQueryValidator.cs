using FluentValidation;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetOtherDocumentQuery
{
    internal class GetOtherDocumentQueryValidator : AbstractValidator<GetOtherDocumentQuery>
    {
        public GetOtherDocumentQueryValidator()
        {
            RuleFor(e => e.OktaId).NotEmpty();
            RuleFor(e => e.InvestorId)
                .NotEmpty()
                .WithMessage("Investor not found");
        }
    }
}

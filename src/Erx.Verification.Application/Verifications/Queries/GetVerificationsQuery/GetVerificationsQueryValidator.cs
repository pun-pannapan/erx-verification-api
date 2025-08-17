using FluentValidation;

namespace Erx.Verification.Application.Verifications.Queries.GetVerificationsQuery
{
    internal class GetVerificationsQueryValidator : AbstractValidator<GetVerificationsQuery>
    {
        public GetVerificationsQueryValidator()
        {
            RuleFor(e => e.InvestorId).NotEmpty();
        }
    }
}

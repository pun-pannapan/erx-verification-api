using FluentValidation;

namespace Erx.Verification.Application.Verifications.Queries.GetVerificationDocumentsQuery
{
    internal class GetVerificationDocumentsQueryValidator : AbstractValidator<GetVerificationDocumentsQuery>
    {
        public GetVerificationDocumentsQueryValidator()
        {
            RuleFor(e => e.Id).NotEmpty();
            RuleFor(e => e.InvestorId).NotEmpty();
        }
    }
}

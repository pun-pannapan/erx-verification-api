using FluentValidation;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetNfcPassprotQuery
{
    internal class GetNfcPassportQueryValidator : AbstractValidator<GetNfcPassportQuery>
    {
        public GetNfcPassportQueryValidator()
        {
            RuleFor(e => e.ApplicationId).NotEmpty();
        }
    }
}

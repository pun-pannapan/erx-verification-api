using FluentValidation;

namespace Erx.Verification.Application.ApiKey.Queries.GetApiKeyQuery
{
    internal class GetApiKeyQueryValidator : AbstractValidator<GetApiKeyQuery>
    {
        public GetApiKeyQueryValidator()
        {
            RuleFor(e => e.ApiKey).NotEmpty();
        }
    }
}

using FluentValidation;

namespace Erx.Verification.Application.ApiKey.Commands.CreateApiKeyCommand
{
    internal class CreateApiKeyCommandValidator : AbstractValidator<CreateApiKeyCommand>
    {
        public CreateApiKeyCommandValidator()
        {
            RuleFor(e => e.Name).NotEmpty();
        }
    }
}

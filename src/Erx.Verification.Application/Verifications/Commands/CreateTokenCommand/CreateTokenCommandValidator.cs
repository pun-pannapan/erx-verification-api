using FluentValidation;

namespace Erx.Verification.Application.Verifications.Commands.CreateTokenCommand
{
    internal class CreateTokenCommandValidator : AbstractValidator<CreateTokenCommand>
    {
        public CreateTokenCommandValidator()
        {
            RuleFor(e => e.OktaId).NotEmpty();
            RuleFor(e => e.InvestorId)
                .NotEmpty()
                .WithMessage("Investor not found");
        }
    }
}

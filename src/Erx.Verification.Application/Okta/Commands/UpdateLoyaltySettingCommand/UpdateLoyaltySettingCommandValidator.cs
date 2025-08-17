using FluentValidation;

namespace Erx.Verification.Application.Okta.Commands.UpdateLoyaltySettingCommand
{
    internal class UpdateLoyaltySettingCommandValidator : AbstractValidator<UpdateLoyaltySettingCommand>
    {
        public UpdateLoyaltySettingCommandValidator()
        {
            RuleFor(e => e.OktaId).NotEmpty();
            RuleFor(e => e.InvestorId)
                .NotEmpty()
                .WithMessage("Investor not found");
        }
    }
}

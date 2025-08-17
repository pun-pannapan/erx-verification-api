using ERX.Axis.Data;
using FluentValidation;
using System;

namespace Erx.Verification.Application.Investors.Commands.UpdateRevenueSharingMethodCommand
{
    internal class UpdateRevenueSharingMethodCommandValidator : AbstractValidator<UpdateRevenueSharingMethodCommand>
    {
        public UpdateRevenueSharingMethodCommandValidator()
        {
            RuleFor(e => e.RevenueSharingMethod)
                .NotEmpty()
                .Must(e => Enum.TryParse(typeof(RevenueSharingMethod), e, true, out _));
            RuleFor(e => e.OktaId).NotEmpty();
            RuleFor(e => e.InvestorId)
                .NotEmpty()
                .WithMessage("Investor not found");
        }
    }
}

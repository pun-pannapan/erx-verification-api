using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using FluentValidation;

namespace Erx.Verification.Application.Verifications.Commands.ThaiOtherVerificationDocumentCommand
{
    internal class ThaiOtherVerificationDocumentCommandValidator : AbstractValidator<ThaiOtherVerificationDocumentCommand>
    {
        public ThaiOtherVerificationDocumentCommandValidator(ICache cache)
        {
            RuleFor(e => e.Channel)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .EnumType(typeof(VerificationChannel));

            RuleFor(e => e.Token)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .ValidateToken(cache);

            RuleFor(e => e.OktaId).NotEmpty();

            RuleFor(e => e.InvestorId)
                .NotEmpty()
                .WithMessage("Investor not found");

            RuleFor(e => e.File).NotNull();

            RuleFor(e => e.Type)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .EnumType(typeof(VerificationDocumentType));
        }
    }
}

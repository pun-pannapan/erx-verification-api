using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification;
using FluentValidation;
using System;

namespace Erx.Verification.Application.Verifications.Commands.OtherVerificationDocumentCommand
{
    internal class OtherVerificationDocumentCommandValidator : AbstractValidator<OtherVerificationDocumentCommand>
    {
        public OtherVerificationDocumentCommandValidator(ICache cache, IExchangeRepository<VerificationModel> repository)
        {
            RuleFor(e => e.OktaId).NotEmpty();
            RuleFor(e => e.InvestorId)
                .NotNull()
                .WithMessage("Investor not found");
            RuleFor(e => e.File).NotNull();
            RuleFor(e => e.Type)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(e => Enum.TryParse(typeof(VerificationDocumentType), e, true, out _))
                .WithMessage("Invalid verification document type");
            RuleFor(e => e.Token)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .ValidateToken(cache);
        }
    }
}

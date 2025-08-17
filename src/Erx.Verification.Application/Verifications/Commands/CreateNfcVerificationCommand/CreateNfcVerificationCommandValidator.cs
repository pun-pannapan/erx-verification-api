using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification;
using FluentValidation;

namespace Erx.Verification.Application.Verifications.Commands.CreateNfcVerificationCommand
{
    internal class CreateNfcVerificationCommandValidator : AbstractValidator<CreateNfcVerificationCommand>
    {
        public CreateNfcVerificationCommandValidator(ICache cache, IExchangeRepository<VerificationModel> repository)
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
                .NotNull()
                .WithMessage("Investor not found");

            RuleFor(e => e.Gender)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .EnumType(typeof(Gender));

            RuleFor(e => e.DateOfBirth)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");

            RuleFor(e => e.DateOfExpire)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");

            RuleFor(e => e.Mrz).NotEmpty();

            RuleFor(e => e.PassportImage).NotNull();

            RuleFor(e => e.NfcImage).NotNull();
        }
    }
}

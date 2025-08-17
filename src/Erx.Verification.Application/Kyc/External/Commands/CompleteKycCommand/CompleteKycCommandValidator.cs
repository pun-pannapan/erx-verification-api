using System;
using System.Threading;
using System.Threading.Tasks;
using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Verification.Kyc;
using FluentValidation;
using FluentValidation.Results;

namespace Erx.Verification.Application.Kyc.External.Commands.CompleteKycCommand
{
    internal class CompleteKycCommandValidator : AbstractValidator<CompleteKycCommand>
    {
        private readonly IVerificationRepository<KycApplication> _kycRepository;

        public CompleteKycCommandValidator(IVerificationRepository<KycApplication> kycRepository)
        {
            _kycRepository = kycRepository;
        }

        public override async Task<ValidationResult> ValidateAsync(ValidationContext<CompleteKycCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.WebHookUrl)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Url();

            RuleFor(e => e.ReferenceId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MustAsync(async (model, e, token) =>
                {
                    var kyc = await _kycRepository.GetEntityByIdAsync(model.ReferenceId);
                    return kyc is not null;
                })
                .WithMessage("Reference not found")
                .MustAsync(async (model, e, token) =>
                {
                    var kyc = await _kycRepository.GetEntityByIdAsync(model.ReferenceId);
                    var isThaiNationality = string.Equals(kyc.Nationality.English, "Thai", StringComparison.InvariantCultureIgnoreCase);
                    switch (isThaiNationality)
                    {
                        case true when
                            string.IsNullOrWhiteSpace(kyc.NationalIdCard.FrontImageReferenceId) &&
                            string.IsNullOrWhiteSpace(kyc.NationalIdCard.BackImageReferenceId):
                        case false when
                            string.IsNullOrWhiteSpace(kyc.Passport.ImageReferenceId):
                            return false;
                        default:
                            return true;
                    }
                })
                .WithMessage("Identification document not found")
                .MustAsync(async (model, e, token) =>
                {
                    var kyc = await _kycRepository.GetEntityByIdAsync(model.ReferenceId);
                    return !string.IsNullOrWhiteSpace(kyc.SelfieReferenceId);
                })
                .WithMessage("Selfie video not found");

            return await base.ValidateAsync(context, cancellation);
        }
    }
}

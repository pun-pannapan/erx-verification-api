using System;
using System.Threading;
using System.Threading.Tasks;
using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using FluentValidation;
using FluentValidation.Results;

namespace Erx.Verification.Application.Kyc.External.Commands.UploadDocumentCommand
{
    internal class UploadDocumentCommandValidator : AbstractValidator<UploadDocumentCommand>
    {
        private readonly IVerificationRepository<KycApplication> _kycRepository;

        public UploadDocumentCommandValidator(IVerificationRepository<KycApplication> kycRepository)
        {
            _kycRepository = kycRepository;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<UploadDocumentCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.Type)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .EnumType(typeof(FileType))
                .MustAsync(async (model, e, token) =>
                {
                    var kyc = await _kycRepository.GetEntityByIdAsync(model.ReferenceId);
                    if (kyc is null) return false;

                    var fileType = Enum.Parse<FileType>(e, true);
                    if (fileType is not FileType.Passport &&
                        fileType is not FileType.NationalIdFront &&
                        fileType is not FileType.NationalIdBack)
                        return true;
                    var isThaiNationality = string.Equals(kyc.Nationality.English, "Thai", StringComparison.InvariantCultureIgnoreCase);
                    switch (isThaiNationality)
                    {
                        case true when fileType == FileType.Passport:
                        case false when fileType is FileType.NationalIdFront or FileType.NationalIdBack:
                            return false;
                        default:
                            return true;
                    }
                })
                .WithMessage("Incorrect document type by nationality, {PropertyValue}");

            RuleFor(e => e.ReferenceId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MustAsync(async (model, e, token) =>
                {
                    var kyc = await _kycRepository.GetEntityByIdAsync(model.ReferenceId);
                    return kyc is not null;
                })
                .WithMessage("Reference not found");

            RuleFor(e => e.File)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(e => e.Length > 0)
                .WithMessage("File content must not be empty");

            return base.ValidateAsync(context, cancellation);
        }
    }
}

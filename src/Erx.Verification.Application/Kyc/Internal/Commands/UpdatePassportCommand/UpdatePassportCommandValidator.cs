using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdatePassportCommand
{
    internal class UpdatePassportCommandValidator : AbstractValidator<UpdatePassportCommand>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IMasterDataRepository<TitleMasterData> _masterDataRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IValidator<UpdateKycApplicationRequest> _validator;

        public UpdatePassportCommandValidator(
            IVerificationRepository<KycApplication> repository,
            IMasterDataRepository<TitleMasterData> masterDataRepository,
            IDateTimeProvider dateTimeProvider,
            IValidator<UpdateKycApplicationRequest> validator)
        {
            _repository = repository;
            _masterDataRepository = masterDataRepository;
            _dateTimeProvider = dateTimeProvider;
            _validator = validator;
        }

        public override async Task<ValidationResult> ValidateAsync(ValidationContext<UpdatePassportCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e).SetValidator(_validator);

            var application = await _repository.GetEntityByIdAsync(context.InstanceToValidate.ApplicationId);
            var isThaiNationality = await Validators.IsThaiNationalityAsync(_repository, context.InstanceToValidate.ApplicationId);

            if (!isThaiNationality.HasValue)
            {
                context.AddFailure("Unable to determine nationality, please update nationality");
                return await base.ValidateAsync(context, cancellation);
            }

            if (isThaiNationality.Value)
            {
                context.AddFailure("Only non Thai nationality is allowed");
                return await base.ValidateAsync(context, cancellation);
            }

            When(e => !application.IsRenewKyc,
                () =>
                {
                    RuleFor(e => e.PassportNumber)
                        .NotEmpty()
                        .MustAsync(async (code, token) =>
                        {
                            var data = await _repository.GetEntityByIdAsync(context.InstanceToValidate.ApplicationId);
                            return data?.Passport?.Ocr?.PassportNumber is null || data?.Passport?.Ocr?.PassportNumber == code;
                        })
                        .WithMessage("OCR Passport does not matched");
                });

            RuleFor(e => e.DateOfExpiry)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd")
                .MustNotExpired(_dateTimeProvider);

            RuleFor(e => e.TitleId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MasterDataIdMustExists(_masterDataRepository, MasterDataType.Title);

            When(e => Validators.IsTitleRequiredDescription(e.TitleId),
                () =>
                {
                    RuleFor(e => e.TitleDescription).NotEmpty();
                });

            RuleFor(e => e.FirstName).NotEmpty();

            RuleFor(e => e.LastName).NotEmpty();

            RuleFor(e => e.DateOfBirth)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd")
                .AgeOverByDate(20, _dateTimeProvider);

            return await base.ValidateAsync(context, cancellation);
        }

    }
}

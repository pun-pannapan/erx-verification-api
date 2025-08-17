using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Kyc.Shared.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.MasterData;
using FluentValidation;
using FluentValidation.Results;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.External.Commands.KycIntegrationCommand
{
    internal class KycIntegrationCommandValidator : AbstractValidator<KycIntegrationCommand>
    {
        private readonly IMasterDataRepository<NationalityMasterData> _nationalityRepository;
        private readonly IMasterDataRepository<CountryMasterData> _countryRepository;
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _masterDataRepository;
        private readonly IValidator<AddressInformation> _addressInformationValidator;
        private readonly IValidator<IOccupation> _occupationValidator;
        private readonly IDateTimeProvider _dateTimeProvider;

        public KycIntegrationCommandValidator(
            IMasterDataRepository<NationalityMasterData> nationalityRepository,
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository,
            IValidator<AddressInformation> addressInformationValidator,
            IValidator<IOccupation> occupationValidator,
            IDateTimeProvider dateTimeProvider,
            IMasterDataRepository<CountryMasterData> countryRepository)
        {
            _nationalityRepository = nationalityRepository;
            _masterDataRepository = masterDataRepository;
            _addressInformationValidator = addressInformationValidator;
            _dateTimeProvider = dateTimeProvider;
            _countryRepository = countryRepository;
            _occupationValidator = occupationValidator;
        }

        public override async Task<ValidationResult> ValidateAsync(ValidationContext<KycIntegrationCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.GeneralInformation).NotEmpty();
            When(e => e.GeneralInformation is not null, ValidateGeneralInformation);

            RuleFor(e => e.Address).NotEmpty();
            When(e => e.Address is not null, ValidateAddress);

            When(e => !string.IsNullOrWhiteSpace(e?.GeneralInformation?.NationalityCode), ValidateIdentificationDocument);
            /*
            RuleFor(e => e.Fatca)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(e => e.IsAcceptedTermsAndConditions)
                .WithMessage("{PropertyName} must be true");
            */
            RuleFor(e => e.Occupation).NotEmpty();
            When(e => e.Occupation is not null, ValidateOccupation);

            RuleFor(e => e.Family).NotEmpty();
            When(e => e.Family is not null, ValidateFamilyInformation);

            RuleFor(e => e.SuitabilityTest).NotEmpty();
            When(e => e.SuitabilityTest is not null, ValidateSuitabilityTest);

            return await base.ValidateAsync(context, cancellation);
        }

        private void ValidateGeneralInformation()
        {
            RuleFor(e => e.GeneralInformation.DateOfBirth)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");

            RuleFor(e => e.GeneralInformation.NationalityCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MasterDataCodeMustExists(_nationalityRepository, MasterDataType.Nationality)
                .MustAllowedNationalities(_nationalityRepository, MasterDataType.Nationality);

            RuleFor(e => e.GeneralInformation.TitleCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MasterDataCodeMustExists(_masterDataRepository, MasterDataType.Title);

            When(e => new[] { "0101699998", "0101699999" }.Any(f => f == e.GeneralInformation.TitleCode),
                () =>
                {
                    RuleFor(e => e.GeneralInformation.TitleDescription).NotEmpty();
                });

            RuleFor(e => e.GeneralInformation.FirstNameEnglish).NotEmpty();

            RuleFor(e => e.GeneralInformation.LastNameEnglish).NotEmpty();

            WhenAsync((e, token) => IsThaiAsync(e.GeneralInformation.NationalityCode, token), () =>
            {
                RuleFor(e => e.GeneralInformation.FirstNameThai).NotEmpty();

                RuleFor(e => e.GeneralInformation.LastNameThai).NotEmpty();
            });

            RuleFor(e => e.GeneralInformation.EmailAddress)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .EmailAddress();
        }

        private void ValidateAddress()
        {
            RuleFor(e => e.Address.HouseRegistered).NotEmpty();
            When(e => e.Address?.HouseRegistered is not null, () =>
            {
                RuleFor(e => e.Address.HouseRegistered).SetValidator(_addressInformationValidator);
            });

            RuleFor(e => e.Address.Current).NotEmpty();
            When(e => e.Address?.Current is not null, () =>
            {
                RuleFor(e => e.Address.Current).SetValidator(_addressInformationValidator);
            });
        }

        private void ValidateIdentificationDocument()
        {
            WhenAsync((e, token) => IsThaiAsync(e.GeneralInformation.NationalityCode, token), () =>
            {
                RuleFor(e => e.Passport).Empty();
                RuleFor(e => e.NationalIdCard).NotEmpty();
                When(e => e.NationalIdCard is not null, () =>
                {
                    RuleFor(e => e.NationalIdCard.ExpiryDate)
                        .Cascade(CascadeMode.Stop)
                        .NotEmpty()
                        .DateTimeFormat("yyyy-MM-dd")
                        .MustNotExpired(_dateTimeProvider);

                    RuleFor(e => e.NationalIdCard.IdCardNumber)
                        .Cascade(CascadeMode.Stop)
                        .NotEmpty()
                        .ThaiIdCardNumber();

                    RuleFor(e => e.NationalIdCard.LaserId)
                        .Cascade(CascadeMode.Stop)
                        .NotEmpty();
                });
            }).Otherwise(() =>
            {
                RuleFor(e => e.NationalIdCard).Empty();
                RuleFor(e => e.Passport).NotEmpty();
                When(e => e.Passport is not null, () =>
                {
                    RuleFor(e => e.Passport.CountryCode)
                        .Cascade(CascadeMode.Stop)
                        .NotEmpty()
                        .MasterDataCodeMustExists(_countryRepository, MasterDataType.Country);

                    RuleFor(e => e.Passport.ExpiryDate)
                        .Cascade(CascadeMode.Stop)
                        .NotEmpty()
                        .DateTimeFormat("yyyy-MM-dd")
                        .MustNotExpired(_dateTimeProvider);

                    RuleFor(e => e.Passport.DateOfBirth)
                        .Cascade(CascadeMode.Stop)
                        .NotEmpty()
                        .DateTimeFormat("yyyy-MM-dd")
                        .AgeOverByDate(20, _dateTimeProvider);

                    RuleFor(e => e.Passport.PassportNumber).NotEmpty();
                });
            });
        }

        private void ValidateOccupation()
        {
            RuleFor(e => e.Occupation).SetValidator(_occupationValidator);

            RuleFor(e => e.Occupation.CompanyName).NotEmpty();

            // Same as current
            RuleFor(e => e.Occupation.CompanyAddress).NotEmpty();
            When(e => e.Occupation.CompanyAddress is not null, () =>
            {
                RuleFor(e => e.Occupation.CompanyAddress).SetValidator(_addressInformationValidator);
            });

            RuleFor(e => e.Occupation.Income).NotEmpty();
            When(e => e.Occupation.Income is not null, () =>
            {
                RuleFor(e => e.Occupation.Income.IncomeRangeId)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .MasterDataIdMustExists(_masterDataRepository, MasterDataType.IncomeRange);

                RuleFor(e => e.Occupation.Income.CountryCode)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .MasterDataCodeMustExists(_countryRepository, MasterDataType.Country);

                RuleFor(e => e.Occupation.Income.SourceOfIncomeId)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .MasterDataIdMustExists(_masterDataRepository, MasterDataType.SourceOfIncome);

                When(
                    e => new[] { "8885d9547b674ac48295a9282f261047" }.Any(f => f == e.Occupation.Income.SourceOfIncomeId),
                    () =>
                    {
                        RuleFor(e => e.Occupation.Income.SourceOfIncomeDescription).NotEmpty();
                    });
            });

            RuleFor(e => e.Occupation.EducationLevelCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MasterDataCodeMustExists(_masterDataRepository, MasterDataType.EducationLevel);
        }

        private void ValidateFamilyInformation()
        {
            When(e => e.Family.IsMarried, () =>
            {
                RuleFor(e => e.Family.Spouse).NotEmpty();
                When(e => e.Family.Spouse is not null, () =>
                {
                    RuleFor(e => e.Family.Spouse.TitleCode)
                        .Cascade(CascadeMode.Stop)
                        .NotEmpty()
                        .MasterDataCodeMustExists(_masterDataRepository, MasterDataType.Title);

                    When(e => new[] { "0101699998", "0101699999" }.Any(f => f == e.Family.Spouse.TitleCode),
                        () =>
                        {
                            RuleFor(e => e.Family.Spouse.TitleDescription).NotEmpty();
                        });

                    RuleFor(e => e.Family.Spouse.FirstName).NotEmpty();

                    RuleFor(e => e.Family.Spouse.LastName).NotEmpty();
                });
            }).Otherwise(() =>
            {
                RuleFor(e => e.Family.Spouse).Empty();
            });

            RuleFor(e => e.Family.Aml).NotEmpty();
            When(e => e.Family.Aml is not null, () =>
            {
                When(e => e.Family.Aml.IsAml, () =>
                {
                    RuleFor(e => e.Family.Aml.Year).NotEmpty();
                    RuleFor(e => e.Family.Aml.Description).NotEmpty();
                }).Otherwise(() =>
                {
                    RuleFor(e => e.Family.Aml.Year).Empty();
                    RuleFor(e => e.Family.Aml.Description).Empty();
                });
            });

            RuleFor(e => e.Family.IsConfirmedUltimateBeneficialOwner)
                .Must(e => e)
                .WithMessage("{PropertyName} must be true");
        }

        private void ValidateSuitabilityTest()
        {
            RuleFor(e => e.SuitabilityTest.IsAcceptedRisk)
                .Must(e => e)
                .WithMessage("{PropertyName} must be true");

            RuleFor(e => e.SuitabilityTest.SuitabilityQuestions)
                .Must(e => e.Count >= 12)
                .WithMessage("{PropertyName} must be completed");
        }

        private async Task<bool> IsThaiAsync(string code, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(code)) return false;
            var model = await _nationalityRepository.GetEntityByCodeAsync(
                code,
                MasterDataType.Nationality,
                token: token);
            return model is not null && string.Equals(model.English, "Thai", StringComparison.InvariantCultureIgnoreCase);
        }
    }
}

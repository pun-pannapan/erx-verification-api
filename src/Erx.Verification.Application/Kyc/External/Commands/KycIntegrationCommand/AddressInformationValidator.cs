using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.MasterData;
using FluentValidation;
using FluentValidation.Results;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.External.Commands.KycIntegrationCommand
{
    internal class AddressInformationValidator : AbstractValidator<AddressInformation>
    {
        private readonly IMasterDataRepository<CountryMasterData> _countryRepository;
        private readonly IMasterDataRepository<SubDistrictMasterData> _subDistrictRepository;
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _masterDataRepository;

        public AddressInformationValidator(
            IMasterDataRepository<CountryMasterData> countryRepository,
            IMasterDataRepository<SubDistrictMasterData> subDistrictRepository,
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository)
        {
            _countryRepository = countryRepository;
            _subDistrictRepository = subDistrictRepository;
            _masterDataRepository = masterDataRepository;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<AddressInformation> context, CancellationToken cancellation = new CancellationToken())
        {
            WhenAsync((e, token) => IsThailandAsync(e.CountryCode, token),
                    () =>
                    {
                        RuleFor(e => e.ForeignAddress).Empty();
                        RuleFor(e => e.ThailandAddress).NotNull();
                        When(e => e?.ThailandAddress is not null, () =>
                        {
                            RuleFor(e => e.ThailandAddress.AddressNumber).NotEmpty();
                            RuleFor(e => e.ThailandAddress.SubDistrictCode).NotEmpty();
                            RuleFor(e => e.ThailandAddress.DistrictCode).NotEmpty();
                            RuleFor(e => e.ThailandAddress.ProvinceCode).NotEmpty();

                            When(e => !string.IsNullOrWhiteSpace(e.ThailandAddress.SubDistrictCode) &&
                                      !string.IsNullOrWhiteSpace(e.ThailandAddress.DistrictCode) &&
                                      !string.IsNullOrWhiteSpace(e.ThailandAddress.ProvinceCode),
                                () =>
                                {
                                    RuleFor(e => e.ThailandAddress)
                                        .ThailandAddressMustValid(_subDistrictRepository, _masterDataRepository);
                                });
                        });
                    })
                    .Otherwise(() =>
                    {
                        RuleFor(e => e.ThailandAddress).Null();
                        RuleFor(e => e.ForeignAddress).NotNull();
                        When(e => e?.ForeignAddress is not null, () =>
                        {
                            RuleFor(e => e.ThailandAddress.AddressNumber).NotEmpty();
                            RuleFor(e => e.ForeignAddress.PostalCode).NotEmpty();
                        });
                    });

            return base.ValidateAsync(context, cancellation);
        }

        private async Task<bool> IsThailandAsync(string code, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(code)) return false;
            var model = await _countryRepository.GetEntityByCodeAsync(
                code,
                MasterDataType.Country,
                token: token);
            return model is not null && string.Equals(model.English, "Thailand", StringComparison.InvariantCultureIgnoreCase);
        }
    }
}

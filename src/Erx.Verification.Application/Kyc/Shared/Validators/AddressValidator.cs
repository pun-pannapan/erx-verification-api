using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Kyc.Shared.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.MasterData;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Shared.Validators
{
    internal class AddressValidator : AbstractValidator<IAddress>
    {
        private readonly IMasterDataRepository<CountryMasterData> _countryRepository;
        private readonly IMasterDataRepository<SubDistrictMasterData> _subDistrictRepository;
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _masterDataRepository;

        public AddressValidator(
            IMasterDataRepository<CountryMasterData> countryRepository,
            IMasterDataRepository<SubDistrictMasterData> subDistrictRepository,
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository)
        {
            _countryRepository = countryRepository;
            _subDistrictRepository = subDistrictRepository;
            _masterDataRepository = masterDataRepository;
        }

        public override async Task<ValidationResult> ValidateAsync(ValidationContext<IAddress> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.CountryId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MasterDataIdMustExists(_countryRepository, MasterDataType.Country);

            When(e => e.CountryId == "64cedf6b39ed4c19a99397ae3abd3b21", () =>
            {
                RuleFor(e => e.AddressNumber).NotEmpty();
                RuleFor(e => e.ProvinceId).NotEmpty();
                RuleFor(e => e.DistrictId).NotEmpty();
                RuleFor(e => e.SubDistrictId).NotEmpty();

                When(e => !string.IsNullOrWhiteSpace(e.SubDistrictId) &&
                          !string.IsNullOrWhiteSpace(e.DistrictId) &&
                          !string.IsNullOrWhiteSpace(e.ProvinceId),
                    () =>
                    {
                        RuleFor(e => e)
                            .ThailandAddressMustValid(_subDistrictRepository, _masterDataRepository);
                    });
            }).Otherwise(() =>
            {
                RuleFor(e => e.AddressNumber).NotEmpty();
                RuleFor(e => e.City).NotEmpty();
                RuleFor(e => e.StateProvince).NotEmpty();
                RuleFor(e => e.PostalCode).NotEmpty();
            });

            return await base.ValidateAsync(context, cancellation);
        }
    }
}

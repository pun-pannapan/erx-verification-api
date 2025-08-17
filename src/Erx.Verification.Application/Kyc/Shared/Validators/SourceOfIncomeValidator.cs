using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Kyc.Shared.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.MasterData;
using FluentValidation;
using FluentValidation.Results;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Shared.Validators
{
    internal class SourceOfIncomeValidator : AbstractValidator<ISourceOfIncome>
    {
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _masterDataRepository;
        private readonly IMasterDataRepository<CountryMasterData> _countryRepository;

        public SourceOfIncomeValidator(
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository,
            IMasterDataRepository<CountryMasterData> countryRepository)
        {
            _masterDataRepository = masterDataRepository;
            _countryRepository = countryRepository;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<ISourceOfIncome> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.SourceOfIncomeId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MasterDataIdMustExists(_masterDataRepository, MasterDataType.SourceOfIncome);

            When(e => new[] { "8885d9547b674ac48295a9282f261047" }.Any(f => f == e.SourceOfIncomeId),
                () =>
                {
                    RuleFor(e => e.SourceOfIncomeDescription).NotEmpty();
                });

            RuleFor(e => e.SourceOfIncomeCountryId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MasterDataIdMustExists(_countryRepository, MasterDataType.Country);

            RuleFor(e => e.IncomeRangeId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MasterDataIdMustExists(_masterDataRepository, MasterDataType.IncomeRange);
            return base.ValidateAsync(context, cancellation);
        }
    }
}

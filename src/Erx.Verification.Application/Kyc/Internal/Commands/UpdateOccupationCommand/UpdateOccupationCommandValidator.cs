using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Kyc.Shared.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateOccupationCommand
{
    internal class UpdateOccupationCommandValidator : AbstractValidator<UpdateOccupationCommand>
    {
        private readonly IValidator<IAddress> _companyAddressValidatorValidator;
        private readonly IValidator<ISourceOfIncome> _sourceOfIncomeValidator;
        private readonly IValidator<IOccupation> _occupationValidator;
        private readonly IValidator<UpdateKycApplicationRequest> _applicationValidator;
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _masterDataRepository;

        public UpdateOccupationCommandValidator(
            IValidator<IAddress> companyAddressValidatorValidator,
            IValidator<IOccupation> occupationValidator,
            IValidator<UpdateKycApplicationRequest> applicationValidator,
            IValidator<ISourceOfIncome> sourceOfIncomeValidator,
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository)
        {
            _companyAddressValidatorValidator = companyAddressValidatorValidator;
            _occupationValidator = occupationValidator;
            _applicationValidator = applicationValidator;
            _sourceOfIncomeValidator = sourceOfIncomeValidator;
            _masterDataRepository = masterDataRepository;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateOccupationCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e).SetValidator(_applicationValidator);

            RuleFor(e => e).SetValidator(_occupationValidator);

            RuleFor(e => e).SetValidator(_sourceOfIncomeValidator);

            RuleFor(e => e.CompanyAddress).NotEmpty();

            When(e => e?.CompanyAddress is not null, () =>
            {
                RuleFor(e => e.CompanyAddress).SetValidator(_companyAddressValidatorValidator);
            });

            RuleFor(e => e.InvestmentObjectiveId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MasterDataIdMustExists(_masterDataRepository, MasterDataType.InvestmentObjective);

            When(e => e.InvestmentObjectiveId == "5affd3b616554f24937d278f41bfe84e", () =>
            {
                RuleFor(e => e.InvestmentObjectiveDescription).NotEmpty();
            });

            return base.ValidateAsync(context, cancellation);
        }
    }
}

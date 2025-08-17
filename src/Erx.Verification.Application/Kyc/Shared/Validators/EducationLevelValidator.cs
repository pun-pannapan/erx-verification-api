using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Kyc.Shared.Interfaces;
using Erx.Verification.Domain.Enums;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Shared.Validators
{
    internal class EducationLevelValidator : AbstractValidator<IEducationLevel>
    {
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _masterDataRepository;

        public EducationLevelValidator(IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository)
        {
            _masterDataRepository = masterDataRepository;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<IEducationLevel> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.EducationLevelId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MasterDataIdMustExists(_masterDataRepository, MasterDataType.EducationLevel);
            return base.ValidateAsync(context, cancellation);
        }
    }
}

using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.MasterData;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateNationalityCommand
{
    internal class UpdateNationalityCommandValidator : AbstractValidator<UpdateNationalityCommand>
    {
        private readonly IMasterDataRepository<NationalityMasterData> _masterDataRepository;
        private readonly IValidator<UpdateKycApplicationRequest> _validator;

        public UpdateNationalityCommandValidator(
            IMasterDataRepository<NationalityMasterData> masterDataRepository,
            IValidator<UpdateKycApplicationRequest> validator)
        {
            _masterDataRepository = masterDataRepository;
            _validator = validator;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateNationalityCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e).SetValidator(_validator);

            RuleFor(e => e.NationalityId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MasterDataIdMustExists(_masterDataRepository, MasterDataType.Nationality);

            return base.ValidateAsync(context, cancellation);
        }
    }
}

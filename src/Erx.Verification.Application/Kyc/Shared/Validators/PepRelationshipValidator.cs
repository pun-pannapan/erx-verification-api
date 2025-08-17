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
    internal class PepRelationshipValidator : AbstractValidator<IPepRelationship>
    {
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _masterDataRepository;

        public PepRelationshipValidator(IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository)
        {
            _masterDataRepository = masterDataRepository;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<IPepRelationship> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.RelationshipId)
                .NotEmpty()
                .MasterDataIdMustExists(_masterDataRepository, MasterDataType.PepRelationship);

            When(e => e.RelationshipId == "3678ba5938754002a2be07a108f0bf7d", () =>
            {
                RuleFor(e => e.RelationshipDescription).NotEmpty();
            });

            RuleFor(e => e.Name).NotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}

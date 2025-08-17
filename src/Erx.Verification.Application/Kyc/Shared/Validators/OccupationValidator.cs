using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Kyc.Shared.Interfaces;
using Erx.Verification.Domain.Enums;
using FluentValidation;
using FluentValidation.Results;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Shared.Validators
{
    internal class OccupationValidator : AbstractValidator<IOccupation>
    {
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _masterDataRepository;

        public OccupationValidator(IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository)
        {
            _masterDataRepository = masterDataRepository;
        }

        public override async Task<ValidationResult> ValidateAsync(ValidationContext<IOccupation> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.OccupationId).NotEmpty();
            RuleFor(e => e.CompanyName).NotEmpty();

            WhenAsync((e, token) => HasChildDataAsync(e.OccupationId, MasterDataType.BusinessType, token), () =>
            {
                RuleFor(e => e.BusinessTypeId)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .MasterDataIdMustExists(_masterDataRepository, MasterDataType.BusinessType);
            });

            WhenAsync((e, token) => HasChildDataAsync(e.BusinessTypeId, MasterDataType.JobTitle, token), () =>
            {
                RuleFor(e => e.JobTitleId)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .MasterDataIdMustExists(_masterDataRepository, MasterDataType.JobTitle);
            });

            When(e => !string.IsNullOrWhiteSpace(e.OccupationId) &&
                      !string.IsNullOrWhiteSpace(e.BusinessTypeId),
                () =>
                {
                    RuleFor(e => e).OccupationMustValid(_masterDataRepository);
                });

            When(e => new[] { "9cbfe8434fe247019683fabfd993c76b" }.Any(f => f == e.JobTitleId),
                () =>
                {
                    RuleFor(e => e.JobTitleDescription).NotEmpty();
                });

            When(e => new[] { "0facfbfa352a4b17971e850cef41645a", "0eb557a3d7a54b0ea493327bb849b268", "90c2749151224643a3c4323d19853d70" }.Any(f => f == e.BusinessTypeId),
                () =>
                {
                    RuleFor(e => e.BusinessTypeDescription).NotEmpty();
                });

            When(e => new[] { "a209512b76b940d4a1d0f9a09f2a3fbe" }.Any(f => f == e.OccupationId),
                () =>
                {
                    RuleFor(e => e.OccupationDescription).NotEmpty();
                });

            return await base.ValidateAsync(context, cancellation);
        }

        private async Task<bool> HasChildDataAsync(string parentId, MasterDataType type, CancellationToken cancellationToken)
        {
            var data = await _masterDataRepository.QueryDefinitionAsync(
                e => e.Where(f => f.Type == type && f.ParentIds.Contains(parentId)), cancellationToken);
            return data.ToList().Any();
        }
    }
}

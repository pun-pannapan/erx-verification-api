using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification.Kyc;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.OcrThailandIdCardFrontCommand
{
    internal class OcrThailandIdCardFrontResultValidator : AbstractValidator<OcrThailandIdCardFrontResult>
    {
        private readonly IExchangeRepository<Investor> _repository;
        private readonly IVerificationRepository<KycApplication> _applicationRepository;

        public OcrThailandIdCardFrontResultValidator(
            IExchangeRepository<Investor> repository,
            IVerificationRepository<KycApplication> applicationRepository)
        {
            _repository = repository;
            _applicationRepository = applicationRepository;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<OcrThailandIdCardFrontResult> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e).NotEmpty();

            When(e => e is not null, () =>
            {
                RuleFor(e => e.IdNumber)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .ThaiIdCardNumber()
                    .IsNotDuplicateThaiIdCardNumber(_repository, context.InstanceToValidate.InvestorId)
                    .IsNotDuplicateThaiIdCardNumber(_applicationRepository, context.InstanceToValidate.InvestorGuid);
            });

            return base.ValidateAsync(context, cancellation);
        }
    }
}

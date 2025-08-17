using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Verification.Kyc;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.ApproveRiskLevel3Command
{
    internal class ApproveRiskLevel3CommandValidator : AbstractValidator<ApproveRiskLevel3Command>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IValidator<RiskApprovalInformation> _riskApprovalInformationValidator;

        public ApproveRiskLevel3CommandValidator(IVerificationRepository<KycApplication> repository, IValidator<RiskApprovalInformation> riskApprovalInformationValidator)
        {
            _repository = repository;
            _riskApprovalInformationValidator = riskApprovalInformationValidator;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<ApproveRiskLevel3Command> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.Id)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MustValidId(_repository);

            RuleFor(e => e.Approve1).NotEmpty();
            When(e => e.Approve1 is not null, () =>
            {
                RuleFor(e => e.Approve1).SetValidator(_riskApprovalInformationValidator);
            });

            RuleFor(e => e.Approve2).NotEmpty();
            When(e => e.Approve2 is not null, () =>
            {
                RuleFor(e => e.Approve2).SetValidator(_riskApprovalInformationValidator);
            });

            RuleFor(e => e.Name).NotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}

using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Domain.Models.Verification.Kyc;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.ApproveRiskLevel3Command
{
    internal class RiskApprovalInformationValidator : AbstractValidator<RiskApprovalInformation>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<RiskApprovalInformation> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.Reason).NotEmpty();

            RuleFor(e => e.Date)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");

            RuleFor(e => e.Name).NotEmpty();

            RuleFor(e => e.Status)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .EnumType(typeof(ApproveStatus));

            return base.ValidateAsync(context, cancellation);
        }
    }
}

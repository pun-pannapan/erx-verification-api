using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Domain.Models.Verification.Kyc;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.CreateRiskUpdateApprovesCommand
{
    internal class ApproveValidator : AbstractValidator<Approve>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<Approve> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.Status).EnumType(typeof(ApproveStatus));

            RuleFor(e => e.DateTime).DateTimeFormat("yyyy-MM-dd");

            RuleFor(e => e.Name).NotEmpty();

            RuleFor(e => e.Reason).NotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}

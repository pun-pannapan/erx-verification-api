using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateExternalInvestorFlagCommand;

internal class UpdateExternalInvestorFlagCommandValidator : AbstractValidator<UpdateExternalInvestorFlagCommand>
{
    public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateExternalInvestorFlagCommand> context, CancellationToken cancellation = new CancellationToken())
    {
        RuleFor(e => e.InvestorId).NotEmpty();

        return base.ValidateAsync(context, cancellation);
    }
}

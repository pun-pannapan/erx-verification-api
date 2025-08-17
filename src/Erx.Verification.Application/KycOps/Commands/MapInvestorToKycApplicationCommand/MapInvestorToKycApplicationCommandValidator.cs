using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.MapInvestorToKycApplicationCommand
{
    internal class MapInvestorToKycApplicationCommandValidator : AbstractValidator<MapInvestorToKycApplicationCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<MapInvestorToKycApplicationCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}

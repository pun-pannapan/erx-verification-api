using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.CreateReKycApplicationCommand
{
    internal class CreateReKycApplicationCommandValidator : AbstractValidator<CreateReKycApplicationCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<CreateReKycApplicationCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}

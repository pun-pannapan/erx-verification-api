using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateKycApplicationCommand
{
    internal class UpdateKycApplicationCommandValidator : AbstractValidator<UpdateKycApplicationCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateKycApplicationCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.Application).NotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}

using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.UpdateReKycDuplicateCommand
{
    internal class UpdateReKycDuplicateCommandValidator : AbstractValidator<UpdateReKycDuplicateCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<UpdateReKycDuplicateCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(x => x.OktaId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}

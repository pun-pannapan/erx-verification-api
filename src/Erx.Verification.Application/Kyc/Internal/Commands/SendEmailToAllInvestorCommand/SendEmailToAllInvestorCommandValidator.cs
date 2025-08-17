using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.SendEmailToAllInvestorCommand
{
    internal class SendEmailToAllInvestorCommandValidator : AbstractValidator<SendEmailToAllInvestorCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<SendEmailToAllInvestorCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(x => x.Content)
                .Cascade(CascadeMode.Stop)
                .NotEmpty();

            RuleFor(x => x.Subject)
                .Cascade(CascadeMode.Stop)
                .NotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}

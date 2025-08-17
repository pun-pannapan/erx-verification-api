using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.SendEmailListToInvestorWithAuthenCommand
{
    internal class SendEmailListToInvestorCommandValidator : AbstractValidator<SendEmailListToInvestorWithAuthenCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<SendEmailListToInvestorWithAuthenCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(x => x.Content)
                .Cascade(CascadeMode.Stop)
                .NotEmpty();

            RuleFor(x => x.Subject)
                .Cascade(CascadeMode.Stop)
                .NotEmpty();

            RuleFor(x => x.EmailList)
               .Cascade(CascadeMode.Stop)
               .NotEmpty();

            RuleForEach(x => x.EmailList)
               .Cascade(CascadeMode.Stop)
               .EmailAddress()
               .NotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}

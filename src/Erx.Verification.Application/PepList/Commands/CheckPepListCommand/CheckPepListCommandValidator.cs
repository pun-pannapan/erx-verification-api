using FluentValidation;
using FluentValidation.Results;
using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.PepList.Commands.CheckPepListCommand
{
    internal class CheckPepListCommandValidator : AbstractValidator<CheckPepListCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<CheckPepListCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            var dateFormat = "yyyy-MM-dd";
            RuleFor(e => e.Date)
           .NotEmpty()
            .Must(e => DateTime.TryParseExact(e, dateFormat, null, DateTimeStyles.AssumeUniversal, out _))
            .WithMessage(e => $"{{PropertyName}} invalid datetime format, use \"{string.Join(" or ", dateFormat)}\" format");

            return base.ValidateAsync(context, cancellation);
        }
    }
}

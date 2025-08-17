using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Investors.Queries.GetMonthlyAccountOpeningReportQuery
{
    internal class GetMonthlyAccountOpeningReportQueryValidator : AbstractValidator<GetMonthlyAccountOpeningReportQuery>
    {
        private readonly IDateTimeProvider _dateTimeProvider;

        public GetMonthlyAccountOpeningReportQueryValidator(IDateTimeProvider dateTimeProvider)
        {
            _dateTimeProvider = dateTimeProvider;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetMonthlyAccountOpeningReportQuery> context, CancellationToken cancellation = default)
        {
            RuleFor(e => e.FromDateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");

            RuleFor(e => e.ToDateTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd")
                .Must(to =>
                {
                    var toDateTime = _dateTimeProvider.Parse(to);
                    var fromDateTime = _dateTimeProvider.Parse(context.InstanceToValidate.FromDateTime);
                    return fromDateTime <= toDateTime;
                })
                .WithMessage("The specified condition was not met for 'ToDateTime'.");

            When(e => !string.IsNullOrEmpty(e.DateOfBirth), () =>
            {
                RuleFor(e => e.DateOfBirth)
                .Must(dateOfBirth => _dateTimeProvider.TryParse(dateOfBirth, out _));
            });

            When(e => !string.IsNullOrEmpty(e.AccountOpenedDate), () =>
            {
                RuleFor(e => e.AccountOpenedDate)
                .Must(accountOpenedDate => _dateTimeProvider.TryParse(accountOpenedDate, out _));
            });

            return base.ValidateAsync(context, cancellation);
        }
    }
}

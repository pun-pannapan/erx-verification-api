using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Application.Interfaces;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Investors.Queries.GetRenewKycReportQuery
{
    public class GetRenewKycReportQueryValidator : AbstractValidator<GetRenewKycReportQuery>
    {
        private readonly IDateTimeProvider _dateTimeProvider;

        public GetRenewKycReportQueryValidator(IDateTimeProvider dateTimeProvider)
        {
            _dateTimeProvider = dateTimeProvider;
        }

        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetRenewKycReportQuery> context, CancellationToken cancellation = default)
        {
            RuleFor(e => e.FromDate)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd");

            RuleFor(e => e.ToDate)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .DateTimeFormat("yyyy-MM-dd")
                .Must(to =>
                {
                    var toDateTime = _dateTimeProvider.Parse(to);
                    var fromDateTime = _dateTimeProvider.Parse(context.InstanceToValidate.FromDate);
                    return fromDateTime <= toDateTime;
                })
                .WithMessage("The specified condition was not met for 'ToDateTime'.");

            return base.ValidateAsync(context, cancellation);
        }
    }
}

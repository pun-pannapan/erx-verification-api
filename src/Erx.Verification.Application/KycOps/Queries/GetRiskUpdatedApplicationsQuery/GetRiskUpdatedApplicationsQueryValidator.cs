using Erx.Verification.Application.ExtensionMethods;
using ERX.Axis.Data;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Queries.GetRiskUpdatedApplicationsQuery
{
    internal class GetRiskUpdatedApplicationsQueryValidator : AbstractValidator<GetRiskUpdatedApplicationsQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetRiskUpdatedApplicationsQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            When(x => !string.IsNullOrWhiteSpace(x.SubmittedDateTime), () =>
            {
                RuleFor(e => e.SubmittedDateTime).DateTimeFormat("yyyy-MM-dd");
            });

            When(x => !string.IsNullOrWhiteSpace(x.CustomerType), () =>
            {
                RuleFor(e => e.CustomerType).EnumType(typeof(CustomerType));
            });

            When(x => x.PreviousRiskLevel is not null, () =>
            {
                RuleFor(e => e.PreviousRiskLevel)
                    .GreaterThanOrEqualTo(2)
                    .LessThanOrEqualTo(3)
                    .WithMessage("Filter column previousRiskLevel must be 2 or 3 only.");
            });

            return base.ValidateAsync(context, cancellation);
        }
    }
}

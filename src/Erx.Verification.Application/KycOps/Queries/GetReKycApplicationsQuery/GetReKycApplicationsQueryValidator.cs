using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Domain.Enums;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Queries.GetReKycApplicationsQuery
{
    internal class GetReKycApplicationsQueryValidator : AbstractValidator<GetReKycApplicationsQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetReKycApplicationsQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            When(x => !string.IsNullOrWhiteSpace(x.SubmittedDateTime), () =>
            {
                RuleFor(e => e.SubmittedDateTime).DateTimeFormat("yyyy-MM-dd");
            });

            When(x => !string.IsNullOrWhiteSpace(x.ComplyAdvantageStatus), () =>
            {
                RuleFor(e => e.ComplyAdvantageStatus).EnumType(typeof(IdentityStatus));
            });

            When(x => !string.IsNullOrWhiteSpace(x.LedStatus), () =>
            {
                RuleFor(e => e.LedStatus).EnumType(typeof(IdentityStatus));
            });

            When(x => !string.IsNullOrWhiteSpace(x.DopaStatus), () =>
            {
                RuleFor(e => e.DopaStatus).EnumType(typeof(IdentityStatus));
            });

            When(x => !string.IsNullOrWhiteSpace(x.MatiStatus), () =>
            {
                RuleFor(e => e.MatiStatus).EnumType(typeof(IdentityStatus));
            });

            return base.ValidateAsync(context, cancellation);
        }
    }
}

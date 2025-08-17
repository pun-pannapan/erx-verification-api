using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Queries.GetKycApplicationExportExcelRejectAndPendingQuery
{
    internal class GetKycApplicationExportExcelRejectAndPendingQueryValidator : AbstractValidator<GetKycApplicationExportExcelRejectAndPendingQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetKycApplicationExportExcelRejectAndPendingQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}

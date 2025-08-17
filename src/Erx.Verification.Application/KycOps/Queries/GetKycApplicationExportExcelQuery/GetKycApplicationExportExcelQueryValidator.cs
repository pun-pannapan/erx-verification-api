using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Queries.GetKycApplicationExportExcelQuery
{
    internal class GetKycApplicationExportExcelQueryValidator : AbstractValidator<GetKycApplicationExportExcelQuery>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<GetKycApplicationExportExcelQuery> context, CancellationToken cancellation = new CancellationToken())
        {
            return base.ValidateAsync(context, cancellation);
        }
    }
}

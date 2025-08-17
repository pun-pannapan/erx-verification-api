using Erx.Verification.Application.ExtensionMethods;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.MasterData.Commands.UploadSecBankBranchMasterDataCommand
{
    internal class UploadSecBankBranchMasterDataCommandValidator : AbstractValidator<UploadSecBankBranchMasterDataCommand>
    {
        public override Task<ValidationResult> ValidateAsync(ValidationContext<UploadSecBankBranchMasterDataCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.File)
                .NotEmpty()
                .FileNotEmpty();

            return base.ValidateAsync(context, cancellation);
        }
    }
}

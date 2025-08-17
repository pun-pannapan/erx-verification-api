using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Domain.Enums;
using FluentValidation;
using FluentValidation.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.MasterData.Commands.UploadMasterDataCommand
{
    internal class UploadMasterDataCommandValidator : AbstractValidator<UploadMasterDataCommand>
    {
        public override async Task<ValidationResult> ValidateAsync(ValidationContext<UploadMasterDataCommand> context, CancellationToken cancellation = new CancellationToken())
        {
            RuleFor(e => e.Type)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .EnumType(typeof(MasterDataType));

            RuleFor(e => e.File)
                .NotEmpty()
                .FileNotEmpty();

            return await base.ValidateAsync(context, cancellation);
        }
    }
}

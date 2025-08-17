using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Domain.Enums;
using FluentValidation;

namespace Erx.Verification.Application.MasterData.Commands.ToggleDeleteMasterDataCommand
{
    internal class ToggleDeleteMasterDataCommandValidator : AbstractValidator<ToggleDeleteMasterDataCommand>
    {
        public ToggleDeleteMasterDataCommandValidator()
        {
            RuleFor(e => e.Id).NotEmpty();
            RuleFor(e => e.Type)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .EnumType(typeof(MasterDataType));
        }
    }
}

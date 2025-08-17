using Erx.Verification.Application.ExtensionMethods;
using Erx.Verification.Domain.Enums;
using FluentValidation;

namespace Erx.Verification.Application.MasterData.Queries.MasterDataQuery
{
    internal class MasterDataQueryValidator : AbstractValidator<MasterDataQuery>
    {
        public MasterDataQueryValidator()
        {
            RuleFor(e => e.Type)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .EnumType(typeof(MasterDataType));
        }
    }
}

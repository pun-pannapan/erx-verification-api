using FluentValidation;
using System;

namespace Erx.Verification.Application.MasterData.Queries.ChildrenDataQuery
{
    internal class ChildrenDataQueryValidator : AbstractValidator<ChildrenDataQuery>
    {
        public ChildrenDataQueryValidator()
        {
            RuleFor(e => e.ParentId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(e => Guid.TryParse(e, out _))
                .WithMessage("Invalid ID");
        }
    }
}

using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Exceptions;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.MasterData.Commands.ToggleDeleteMasterDataCommand
{
    public class ToggleDeleteMasterDataCommand : IRequest<bool>
    {
        public string Type { get; set; }
        public string Id { get; set; }
    }

    internal class ToggleDeleteMasterDataCommandHandler : IRequestHandler<ToggleDeleteMasterDataCommand, bool>
    {
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public ToggleDeleteMasterDataCommandHandler(IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> repository, IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<bool> Handle(ToggleDeleteMasterDataCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetEntityByIdAsync(request.Id, request.Type);
            if (item is null)
            {
                throw new ItemNotFoundException();
            }

            item.IsDeleted = !item.IsDeleted;
            item.ModifiedDateTime = _dateTimeProvider.UtcNow;
            await _repository.UpdateEntityAsync(item);

            return true;
        }
    }
}

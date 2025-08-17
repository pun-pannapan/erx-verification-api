using AutoMapper;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Exceptions;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.MasterData.Commands.UpdateMasterDataCommand
{
    public class UpdateMasterDataCommand : IRequest<UpdateMasterDataCommandResult>
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public string English { get; set; }
        public string Thai { get; set; }
        public List<string> ParentIds { get; set; }
    }

    internal class UpdateMasterDataCommandHandler : IRequestHandler<UpdateMasterDataCommand, UpdateMasterDataCommandResult>
    {
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMapper _mapper;

        public UpdateMasterDataCommandHandler(
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> repository,
            IDateTimeProvider dateTimeProvider,
            IMapper mapper)
        {
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
            _mapper = mapper;
        }

        public async Task<UpdateMasterDataCommandResult> Handle(UpdateMasterDataCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetEntityByIdAsync(request.Id, request.Type);
            if (item is null)
            {
                throw new ItemNotFoundException();
            }

            item.English = request.English;
            item.Thai = request.Thai;
            item.ParentIds = request.ParentIds.Distinct().ToList();
            item.ModifiedDateTime = _dateTimeProvider.UtcNow;

            await _repository.UpdateEntityAsync(item);
            return _mapper.Map<UpdateMasterDataCommandResult>(item);
        }
    }
}

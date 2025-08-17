using AutoMapper;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.MasterData.Commands.CreateMasterDataCommand
{
    public class CreateMasterDataCommand : IRequest<CreateMasterDataCommandResult>
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public string English { get; set; }
        public string Thai { get; set; }
        public string Code { get; set; }
        public List<string> ParentIds { get; set; }
        public bool Overwrite { get; set; }
    }

    internal class CreateMasterDataCommandHandler : IRequestHandler<CreateMasterDataCommand, CreateMasterDataCommandResult>
    {
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _verificationRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMapper _mapper;

        public CreateMasterDataCommandHandler(
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> verificationRepository,
            IDateTimeProvider dateTimeProvider,
            IMapper mapper)
        {
            _verificationRepository = verificationRepository;
            _dateTimeProvider = dateTimeProvider;
            _mapper = mapper;
        }

        public async Task<CreateMasterDataCommandResult> Handle(CreateMasterDataCommand request, CancellationToken cancellationToken)
        {
            var type = Enum.Parse<MasterDataType>(request.Type, true);

            if (!request.Overwrite)
            {
                var isDuplicate =
                    await _verificationRepository.GetEntityByIdAsync(request.Id, type.ToString()) is not null ||
                    (await _verificationRepository.QueryDefinitionAsync(e =>
                            e.Where(f => (f.English == request.English || f.Thai == request.Thai) && f.Type == type),
                        cancellationToken))
                    .ToList()
                    .Any(e => e.ParentIds.Any(request.ParentIds.Contains));

                if (isDuplicate)
                {
                    throw new DuplicatedItemException();
                }
            }

            var data = new Domain.Models.Verification.MasterData.MasterData
            {
                Id = string.IsNullOrWhiteSpace(request.Id) ? Guid.NewGuid().ToString("N") : request.Id,
                CreatedDateTime = _dateTimeProvider.UtcNow,
                Type = type,
                ParentIds = request.ParentIds?.Distinct().ToList(),
                English = request.English,
                Thai = request.Thai,
                Code = request.Code
            };

            if (request.Overwrite)
            {
                await _verificationRepository.UpdateEntityAsync(data);
            }
            else
            {
                await _verificationRepository.CreateEntityAsync(data);
            }

            return _mapper.Map<CreateMasterDataCommandResult>(data);
        }
    }
}

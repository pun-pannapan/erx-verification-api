using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.Configuration.Attributes;
using Erx.Verification.Application.CsvConverters;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.MasterData.Commands.UploadSecChannelOfServiceCommand
{
    public class UploadSecChannelOfServiceCommand : IRequest<UploadSecChannelOfServiceCommandResult>
    {
        public IFormFile File { get; set; }
    }

    internal class UploadSecChannelOfServiceCommandHandler : IRequestHandler<UploadSecChannelOfServiceCommand, UploadSecChannelOfServiceCommandResult>
    {
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UploadSecChannelOfServiceCommandHandler(
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> repository,
            IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<UploadSecChannelOfServiceCommandResult> Handle(UploadSecChannelOfServiceCommand request, CancellationToken cancellationToken)
        {
            var result = new UploadSecChannelOfServiceCommandResult
            {
                Reasons = new List<object>()
            };
            await using var stream = request.File.OpenReadStream();
            using var reader = new StreamReader(stream);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = "|",
                TrimOptions = TrimOptions.Trim
            });
            var line = 2;
            var query = await _repository.QueryDefinitionAsync(e => e.Where(f => f.Type == MasterDataType.ChannelOfService), cancellationToken);
            var currentChannelOfService = query.ToDictionary(k => $"{k.Code}{k.ModifiedDateTime:yyyyMMddHHmmss}");
            await foreach (var record in csv.GetRecordsAsync<FileTemplate>(cancellationToken))
            {
                try
                {
                    var key = $"{record.Code}{record.LastUpdateDateTime:yyyyMMddHHmmss}";
                    if (!currentChannelOfService.TryGetValue(key, out var channelOfService))
                    {
                        await _repository.CreateEntityAsync(new Domain.Models.Verification.MasterData.MasterData
                        {
                            CreatedDateTime = _dateTimeProvider.UtcNow,
                            Id = Guid.NewGuid().ToString("N"),
                            IsDeleted = false,
                            Type = MasterDataType.ChannelOfService,

                            Code = record.Code,
                            English = record.English,
                            Thai = record.Thai,
                            ModifiedDateTime = record.LastUpdateDateTime,
                        });
                        result.Created++;
                        continue;
                    }

                    if (record.Code == channelOfService.Code &&
                        record.LastUpdateDateTime == channelOfService.ModifiedDateTime &&
                        record.English == channelOfService.English &&
                        record.Thai == channelOfService.Thai)
                    {
                        result.Unchanged++;
                        continue;
                    }

                    channelOfService.Code = record.Code;
                    channelOfService.ModifiedDateTime = record.LastUpdateDateTime;
                    channelOfService.English = record.English;
                    channelOfService.Thai = record.Thai;
                    await _repository.UpdateEntityAsync(channelOfService);
                    result.Updated++;
                }
                catch (Exception e)
                {
                    result.Reasons.Add(new
                    {
                        line = line,
                        reason = e.Message
                    });
                }
                finally
                {
                    line++;
                }
            }

            result.Failed = result.Reasons.Count;
            return result;
        }
    }

    internal class FileTemplate
    {
        [Name("service_channel_code")]
        [TypeConverter(typeof(TrimContentConverter))]
        public string Code { get; set; }
        [Name("service_channel_desc_th")]
        [TypeConverter(typeof(TitleCaseConverter))]
        public string Thai { get; set; }
        [Name("service_channel_desc_en")]
        [TypeConverter(typeof(TitleCaseConverter))]
        public string English { get; set; }
        [Name("last_upd_date")]
        public DateTime LastUpdateDateTime { get; set; }
    }
}

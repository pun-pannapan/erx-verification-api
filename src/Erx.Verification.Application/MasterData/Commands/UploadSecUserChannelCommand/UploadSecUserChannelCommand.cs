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

namespace Erx.Verification.Application.MasterData.Commands.UploadSecUserChannelCommand
{
    public class UploadSecUserChannelCommand : IRequest<UploadSecUserChannelCommandResult>
    {
        public IFormFile File { get; set; }
    }

    internal class UploadSecUserChannelCommandHandler : IRequestHandler<UploadSecUserChannelCommand, UploadSecUserChannelCommandResult>
    {
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UploadSecUserChannelCommandHandler(IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> repository, IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<UploadSecUserChannelCommandResult> Handle(UploadSecUserChannelCommand request, CancellationToken cancellationToken)
        {
            var result = new UploadSecUserChannelCommandResult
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
            var query = await _repository.QueryDefinitionAsync(e => e.Where(f => f.Type == MasterDataType.UserChannel), cancellationToken);
            var currentCustomerTypes = query.ToDictionary(k => $"{k.Code}{k.ModifiedDateTime:yyyyMMddHHmmss}");
            await foreach (var record in csv.GetRecordsAsync<FileTemplate>(cancellationToken))
            {
                try
                {
                    var key = $"{record.Code}{record.LastUpdateDateTime:yyyyMMddHHmmss}";
                    if (!currentCustomerTypes.TryGetValue(key, out var customerType))
                    {
                        await _repository.CreateEntityAsync(new Domain.Models.Verification.MasterData.MasterData
                        {
                            CreatedDateTime = _dateTimeProvider.UtcNow,
                            Id = Guid.NewGuid().ToString("N"),
                            IsDeleted = false,
                            Type = MasterDataType.UserChannel,

                            Code = record.Code,
                            English = record.English,
                            Thai = record.Thai,
                            ModifiedDateTime = record.LastUpdateDateTime,
                        });
                        result.Created++;
                        continue;
                    }

                    if (record.Code == customerType.Code &&
                        record.LastUpdateDateTime == customerType.ModifiedDateTime &&
                        record.English == customerType.English &&
                        record.Thai == customerType.Thai)
                    {
                        result.Unchanged++;
                        continue;
                    }

                    customerType.Code = record.Code;
                    customerType.ModifiedDateTime = record.LastUpdateDateTime;
                    customerType.English = record.English;
                    customerType.Thai = record.Thai;
                    await _repository.UpdateEntityAsync(customerType);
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
        [Name("user_channel_code")]
        [TypeConverter(typeof(TrimContentConverter))]
        public string Code { get; set; }
        [Name("user_channel_desc_th")]
        [TypeConverter(typeof(TitleCaseConverter))]
        public string Thai { get; set; }
        [Name("user_channel_desc_en")]
        [TypeConverter(typeof(TitleCaseConverter))]
        public string English { get; set; }
        [Name("last_upd_date")]
        public DateTime LastUpdateDateTime { get; set; }
    }
}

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

namespace Erx.Verification.Application.MasterData.Commands.UploadSecCustomerTypeCommand
{
    public class UploadSecCustomerTypeCommand : IRequest<UploadSecCustomerTypeCommandResult>
    {
        public IFormFile File { get; set; }
    }

    internal class UploadSecCustomerTypeCommandHandler : IRequestHandler<UploadSecCustomerTypeCommand, UploadSecCustomerTypeCommandResult>
    {
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UploadSecCustomerTypeCommandHandler(
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> repository,
            IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<UploadSecCustomerTypeCommandResult> Handle(UploadSecCustomerTypeCommand request, CancellationToken cancellationToken)
        {
            var result = new UploadSecCustomerTypeCommandResult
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
            var query = await _repository.QueryDefinitionAsync(e => e.Where(f => f.Type == MasterDataType.CustomerType), cancellationToken);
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
                            Type = MasterDataType.CustomerType,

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
        [Name("customer_type_code")]
        [TypeConverter(typeof(TrimContentConverter))]
        public string Code { get; set; }
        [Name("customer_type_desc_th")]
        [TypeConverter(typeof(TitleCaseConverter))]
        public string Thai { get; set; }
        [Name("customer_type_desc_en")]
        [TypeConverter(typeof(TitleCaseConverter))]
        public string English { get; set; }
        [Name("last_upd_date")]
        public DateTime LastUpdateDateTime { get; set; }
    }
}

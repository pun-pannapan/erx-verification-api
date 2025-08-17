using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.Configuration.Attributes;
using Erx.Verification.Application.CsvConverters;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.MasterData;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.MasterData.Commands.UploadSecBankMasterDataCommand
{
    public class UploadSecBankMasterDataCommand : IRequest<UploadSecBankMasterDataCommandResult>
    {
        public IFormFile File { get; set; }
    }

    internal class UploadSecBankMasterDataCommandHandler : IRequestHandler<UploadSecBankMasterDataCommand, UploadSecBankMasterDataCommandResult>
    {
        private readonly IMasterDataRepository<BankMasterData> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UploadSecBankMasterDataCommandHandler(IMasterDataRepository<BankMasterData> repository, IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<UploadSecBankMasterDataCommandResult> Handle(UploadSecBankMasterDataCommand request, CancellationToken cancellationToken)
        {
            var result = new UploadSecBankMasterDataCommandResult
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
            var query = await _repository.QueryDefinitionAsync(e => e.Where(f => f.Type == MasterDataType.Bank), cancellationToken);
            var currentBanks = query.ToDictionary(k => $"{k.Code}{k.BankShortName}");
            await foreach (var record in csv.GetRecordsAsync<FileTemplate>(cancellationToken))
            {
                try
                {
                    var key = $"{record.BankCode}{record.BankShortName}";
                    if (!currentBanks.TryGetValue(key, out var bank))
                    {
                        await _repository.CreateEntityAsync(new BankMasterData
                        {
                            CreatedDateTime = _dateTimeProvider.UtcNow,
                            Id = Guid.NewGuid().ToString("N"),
                            IsDeleted = false,
                            Type = MasterDataType.Bank,

                            Code = record.BankCode,
                            BankShortName = record.BankShortName,
                            English = record.English,
                            Thai = record.Thai,
                            ModifiedDateTime = record.LastUpdateDateTime,
                        });
                        result.Created++;
                        continue;
                    }

                    currentBanks.Remove(key);
                    if (record.BankShortName == bank.BankShortName &&
                        record.BankCode == bank.Code &&
                        record.LastUpdateDateTime == bank.ModifiedDateTime &&
                        record.English == bank.English &&
                        record.Thai == bank.Thai)
                    {
                        result.Unchanged++;
                        continue;
                    }

                    bank.BankShortName = record.BankShortName;
                    bank.Code = record.BankCode;
                    bank.ModifiedDateTime = record.LastUpdateDateTime;
                    bank.English = record.English;
                    bank.Thai = record.Thai;
                    await _repository.UpdateEntityAsync(bank);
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

            foreach (var bank in currentBanks)
            {
                bank.Value.IsDeleted = true;
                bank.Value.ModifiedDateTime = _dateTimeProvider.UtcNow;
                await _repository.UpdateEntityAsync(bank.Value);
            }
            result.Failed = result.Reasons.Count;
            return result;
        }
    }

    internal class FileTemplate
    {
        [Name("bank_code")]
        [TypeConverter(typeof(TrimContentConverter))]
        public string BankCode { get; set; }
        [Name("bank_short_name")]
        [TypeConverter(typeof(TrimContentConverter))]
        public string BankShortName { get; set; }
        [Name("bank_name_th")]
        [TypeConverter(typeof(TitleCaseConverter))]
        public string Thai { get; set; }
        [Name("bank_name_en")]
        [TypeConverter(typeof(TitleCaseConverter))]
        public string English { get; set; }
        [Name("last_upd_date")]
        public DateTime LastUpdateDateTime { get; set; }
    }
}

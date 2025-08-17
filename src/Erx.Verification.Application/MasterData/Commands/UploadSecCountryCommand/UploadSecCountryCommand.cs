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

namespace Erx.Verification.Application.MasterData.Commands.UploadSecCountryCommand
{
    public class UploadSecCountryCommand : IRequest<UploadSecCountryCommandResult>
    {
        public IFormFile File { get; set; }
    }

    internal class UploadSecCountryCommandHandler : IRequestHandler<UploadSecCountryCommand, UploadSecCountryCommandResult>
    {
        private readonly IMasterDataRepository<CountryMasterData> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UploadSecCountryCommandHandler(IMasterDataRepository<CountryMasterData> repository, IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<UploadSecCountryCommandResult> Handle(UploadSecCountryCommand request, CancellationToken cancellationToken)
        {
            var result = new UploadSecCountryCommandResult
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
            var query = await _repository.QueryDefinitionAsync(e => e.Where(f => f.Type == MasterDataType.Country), cancellationToken);
            var currentCountries = query.ToDictionary(k => $"{k.Code}{k.CountryShortName}");
            await foreach (var record in csv.GetRecordsAsync<FileTemplate>(cancellationToken))
            {
                try
                {
                    var key = $"{record.CountryCode}{record.CountryShortName}";
                    if (!currentCountries.TryGetValue(key, out var country))
                    {
                        await _repository.CreateEntityAsync(new CountryMasterData
                        {
                            CreatedDateTime = _dateTimeProvider.UtcNow,
                            Id = Guid.NewGuid().ToString("N"),
                            IsDeleted = false,
                            Type = MasterDataType.Country,

                            Code = record.CountryCode,
                            CountryShortName = record.CountryShortName,
                            English = record.English,
                            Thai = record.Thai,
                            ModifiedDateTime = record.LastUpdateDateTime,
                            IsAllowed = true
                        });
                        result.Created++;
                        continue;
                    }

                    currentCountries.Remove(key);
                    if (record.CountryShortName == country.CountryShortName &&
                        record.CountryCode == country.Code &&
                        record.LastUpdateDateTime == country.ModifiedDateTime &&
                        record.English == country.English &&
                        record.Thai == country.Thai)
                    {
                        result.Unchanged++;
                        continue;
                    }

                    country.CountryShortName = record.CountryShortName;
                    country.Code = record.CountryCode;
                    country.ModifiedDateTime = record.LastUpdateDateTime;
                    country.English = record.English;
                    country.Thai = record.Thai;
                    await _repository.UpdateEntityAsync(country);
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

            foreach (var country in currentCountries)
            {
                country.Value.IsDeleted = true;
                country.Value.ModifiedDateTime = _dateTimeProvider.UtcNow;
                await _repository.UpdateEntityAsync(country.Value);
            }

            result.Failed = result.Reasons.Count;
            return result;
        }
    }

    internal class FileTemplate
    {
        [Name("country_code")]
        [TypeConverter(typeof(TrimContentConverter))]
        public string CountryCode { get; set; }
        [Name("country_short_name")]
        [TypeConverter(typeof(TrimContentConverter))]
        public string CountryShortName { get; set; }
        [Name("country_full_name_en")]
        [TypeConverter(typeof(TitleCaseConverter))]
        public string English { get; set; }
        [Name("country_full_name_th")]
        [TypeConverter(typeof(TitleCaseConverter))]
        public string Thai { get; set; }
        [Name("last_upd_date")]
        public DateTime LastUpdateDateTime { get; set; }
    }
}

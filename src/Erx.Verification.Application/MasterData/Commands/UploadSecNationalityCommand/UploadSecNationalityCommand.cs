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

namespace Erx.Verification.Application.MasterData.Commands.UploadSecNationalityCommand
{
    public class UploadSecNationalityCommand : IRequest<UploadSecNationalityCommandResult>
    {
        public IFormFile File { get; set; }
    }

    internal class UploadSecNationalityCommandHandler : IRequestHandler<UploadSecNationalityCommand, UploadSecNationalityCommandResult>
    {
        private readonly IMasterDataRepository<NationalityMasterData> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UploadSecNationalityCommandHandler(IMasterDataRepository<NationalityMasterData> repository, IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<UploadSecNationalityCommandResult> Handle(UploadSecNationalityCommand request, CancellationToken cancellationToken)
        {
            var result = new UploadSecNationalityCommandResult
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
            var query = await _repository.QueryDefinitionAsync(e => e.Where(f => f.Type == MasterDataType.Nationality), cancellationToken);
            var currentNationalities = query.ToDictionary(k => k.Code);
            await foreach (var record in csv.GetRecordsAsync<FileTemplate>(cancellationToken))
            {
                try
                {
                    var key = record.Code;
                    if (!currentNationalities.TryGetValue(key, out var nationality))
                    {
                        await _repository.CreateEntityAsync(new NationalityMasterData
                        {
                            CreatedDateTime = _dateTimeProvider.UtcNow,
                            Id = Guid.NewGuid().ToString("N"),
                            IsDeleted = false,
                            Type = MasterDataType.Nationality,
                            IsAllowed = true,

                            Code = record.Code,
                            English = record.English,
                            Thai = record.Thai,
                            ModifiedDateTime = record.LastUpdateDateTime
                        });
                        result.Created++;
                        continue;
                    }

                    if (record.Code == nationality.Code &&
                        record.LastUpdateDateTime == nationality.ModifiedDateTime &&
                        record.English == nationality.English &&
                        record.Thai == nationality.Thai &&
                        record.Iso2 == nationality.Iso2)
                    {
                        result.Unchanged++;
                        continue;
                    }

                    nationality.Code = record.Code;
                    nationality.ModifiedDateTime = record.LastUpdateDateTime;
                    nationality.English = record.English;
                    nationality.Thai = record.Thai;
                    nationality.Iso2 = record.Iso2;
                    await _repository.UpdateEntityAsync(nationality);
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
        [Name("nationality_code")]
        [TypeConverter(typeof(TrimContentConverter))]
        public string Code { get; set; }
        [Name("nationality_name_en")]
        [TypeConverter(typeof(TitleCaseConverter))]
        public string English { get; set; }
        [Name("nationality_name_th")]
        [TypeConverter(typeof(TitleCaseConverter))]
        public string Thai { get; set; }
        [Name("last_upd_date")]
        public DateTime LastUpdateDateTime { get; set; }
        [Name("country_short_name")]
        public string Iso2 { get; set; }
    }
}

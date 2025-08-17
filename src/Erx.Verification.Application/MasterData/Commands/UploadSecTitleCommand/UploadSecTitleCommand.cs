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

namespace Erx.Verification.Application.MasterData.Commands.UploadSecTitleCommand
{
    public class UploadSecTitleCommand : IRequest<UploadSecTitleCommandResult>
    {
        public IFormFile File { get; set; }
    }

    internal class UploadSecTitleCommandHandler : IRequestHandler<UploadSecTitleCommand, UploadSecTitleCommandResult>
    {
        private readonly IMasterDataRepository<TitleMasterData> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UploadSecTitleCommandHandler(IMasterDataRepository<TitleMasterData> repository, IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<UploadSecTitleCommandResult> Handle(UploadSecTitleCommand request, CancellationToken cancellationToken)
        {
            var result = new UploadSecTitleCommandResult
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
            var query = await _repository.QueryDefinitionAsync(e => e.Where(f => f.Type == MasterDataType.Title), cancellationToken);
            var currentTitles = query.ToDictionary(k => $"{k.Code}{k.ModifiedDateTime:yyyyMMddHHmmss}");
            await foreach (var record in csv.GetRecordsAsync<FileTemplate>(cancellationToken))
            {
                try
                {
                    var key = $"{record.Code}{record.LastUpdateDateTime:yyyyMMddHHmmss}";
                    var titleType = record.Flag switch
                    {
                        "P" => TitleType.Person,
                        "C" => TitleType.Company,
                        _ => TitleType.Unknown
                    };
                    if (!currentTitles.TryGetValue(key, out var title))
                    {
                        await _repository.CreateEntityAsync(new TitleMasterData
                        {
                            CreatedDateTime = _dateTimeProvider.UtcNow,
                            Id = Guid.NewGuid().ToString("N"),
                            IsDeleted = false,
                            Type = MasterDataType.Title,

                            TitleType = titleType,
                            Code = record.Code,
                            English = GetNameEnglish(record.English),
                            Thai = GetNameThai(record.Thai),
                            AbbreviationEnglish = GetNameEnglish(record.AbbreviationEnglish),
                            AbbreviationThai = GetNameThai(record.AbbreviationThai),
                            DescriptionEnglish = record.DescriptionEnglish,
                            DescriptionThai = record.DescriptionThai,
                            Flag = record.Flag,
                            ModifiedDateTime = record.LastUpdateDateTime,
                        });
                        result.Created++;
                        continue;
                    }

                    if (record.Code == title.Code &&
                        record.LastUpdateDateTime == title.ModifiedDateTime &&
                        GetNameEnglish(record.English) == title.English &&
                        GetNameEnglish(record.AbbreviationEnglish) == title.AbbreviationEnglish &&
                        GetNameThai(record.Thai) == title.Thai &&
                        GetNameThai(record.AbbreviationThai) == title.AbbreviationThai &&
                        record.DescriptionEnglish == title.DescriptionEnglish &&
                        record.DescriptionThai == title.DescriptionThai &&
                        record.Flag == title.Flag &&
                        titleType == title.TitleType)
                    {
                        result.Unchanged++;
                        continue;
                    }

                    title.Code = record.Code;
                    title.ModifiedDateTime = record.LastUpdateDateTime;
                    title.English = GetNameEnglish(record.English);
                    title.AbbreviationEnglish = GetNameEnglish(record.AbbreviationEnglish);
                    title.Thai = GetNameThai(record.Thai);
                    title.AbbreviationThai = GetNameThai(record.AbbreviationThai);
                    title.DescriptionEnglish = record.DescriptionEnglish;
                    title.DescriptionThai = record.DescriptionThai;
                    title.Flag = record.Flag;
                    title.TitleType = titleType;
                    await _repository.UpdateEntityAsync(title);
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

        private static string GetNameEnglish(string name)
        {
            return name == "." ? "Other" : name;
        }

        private static string GetNameThai(string name)
        {
            return name == "." ? "อื่น ๆ" : name;
        }
    }

    internal class FileTemplate
    {
        [Name("title_code")]
        [TypeConverter(typeof(TrimContentConverter))]
        public string Code { get; set; }
        [Name("unique_id_type_flag")]
        [TypeConverter(typeof(TrimContentConverter))]
        public string Flag { get; set; }
        [Name("title_name_th")]
        [TypeConverter(typeof(TitleCaseConverter))]
        public string Thai { get; set; }
        [Name("title_name_en")]
        [TypeConverter(typeof(TitleCaseConverter))]
        public string English { get; set; }
        [Name("title_abbr_name_th")]
        [TypeConverter(typeof(TitleCaseConverter))]
        public string AbbreviationThai { get; set; }
        [Name("title_abbr_name_en")]
        [TypeConverter(typeof(TitleCaseConverter))]
        public string AbbreviationEnglish { get; set; }
        [Name("title_desc_th")]
        [TypeConverter(typeof(TitleCaseConverter))]
        public string DescriptionThai { get; set; }
        [Name("title_desc_en")]
        [TypeConverter(typeof(TitleCaseConverter))]
        public string DescriptionEnglish { get; set; }
        [Name("last_upd_date")]
        public DateTime LastUpdateDateTime { get; set; }
    }
}

using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.Configuration.Attributes;
using Erx.Verification.Application.CsvConverters;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Exceptions;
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

namespace Erx.Verification.Application.MasterData.Commands.UploadSecLocationCommand
{
    public class UploadSecLocationCommand : IRequest<UploadSecLocationCommandResult>
    {
        public IFormFile File { get; set; }
    }

    internal class
        UploadSecLocationCommandHandler : IRequestHandler<UploadSecLocationCommand, UploadSecLocationCommandResult>
    {
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _repository;
        private readonly IMasterDataRepository<SubDistrictMasterData> _subDistrictRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly UploadSecLocationCommandResult _result;
        private int _currentLine = 2;

        public UploadSecLocationCommandHandler(
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> repository,
            IDateTimeProvider dateTimeProvider,
            IMasterDataRepository<SubDistrictMasterData> subDistrictRepository)
        {
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
            _subDistrictRepository = subDistrictRepository;
            _result = new UploadSecLocationCommandResult
            {
                Reasons = new List<object>()
            };
        }

        public async Task<UploadSecLocationCommandResult> Handle(UploadSecLocationCommand request,
            CancellationToken cancellationToken)
        {
            await using var stream = request.File.OpenReadStream();
            using var reader = new StreamReader(stream);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = "|",
                TrimOptions = TrimOptions.Trim
            });
            var locations = csv.GetRecords<FileTemplate>().ToList();
            var provinces = locations.Where(e =>
                    !string.IsNullOrWhiteSpace(e.ProvinceNameThai) &&
                    string.IsNullOrWhiteSpace(e.DistrictNameThai) &&
                    string.IsNullOrWhiteSpace(e.SubDistrictNameThai) &&
                    string.IsNullOrWhiteSpace(e.PostalCode))
                .ToList();

            var districts = locations.Where(e =>
                    !string.IsNullOrWhiteSpace(e.ProvinceNameThai) &&
                    !string.IsNullOrWhiteSpace(e.DistrictNameThai) &&
                    string.IsNullOrWhiteSpace(e.SubDistrictNameThai))
                .ToList();

            var subDistricts = locations.Where(e =>
                    !string.IsNullOrWhiteSpace(e.ProvinceNameThai) &&
                    !string.IsNullOrWhiteSpace(e.DistrictNameThai) &&
                    !string.IsNullOrWhiteSpace(e.SubDistrictNameThai))
                .ToList();


            var currentProvinces = await UpsertProvinceAsync(provinces, cancellationToken);

            var currentDistricts = new List<Domain.Models.Verification.MasterData.MasterData>();
            foreach (var province in currentProvinces)
            {
                var batch = districts.Where(e => e.ProvinceNameThai == province.Thai).ToList();
                currentDistricts.AddRange(await UpsertDistrictAsync(province, batch, cancellationToken));
            }

            foreach (var district in currentDistricts)
            {
                var province = currentProvinces.FirstOrDefault(e => e.Id == district.ParentIds.FirstOrDefault());
                if (province is null)
                {
                    throw new ItemNotFoundException();
                }
                var batch = subDistricts.Where(e => e.DistrictNameThai == district.Thai && e.ProvinceNameThai == province.Thai).ToList();
                await UpsertSubDistrictAsync(district, batch, cancellationToken);
            }

            _result.Failed = _result.Reasons.Count;
            return _result;
        }

        private async Task<List<Domain.Models.Verification.MasterData.MasterData>> UpsertProvinceAsync(List<FileTemplate> data, CancellationToken token)
        {
            var query = await _repository.QueryDefinitionAsync(e => e.Where(f => f.Type == MasterDataType.Province), token);
            var currentProvinces = query.ToDictionary(k => k.Code);
            var result = new List<Domain.Models.Verification.MasterData.MasterData>();
            foreach (var province in data)
            {
                try
                {
                    if (!currentProvinces.TryGetValue(province.LocationCode, out var p))
                    {
                        p = new Domain.Models.Verification.MasterData.MasterData
                        {
                            Code = province.LocationCode,
                            CreatedDateTime = _dateTimeProvider.UtcNow,
                            English = province.ProvinceNameEnglish,
                            Thai = province.ProvinceNameThai,
                            Id = Guid.NewGuid().ToString("N"),
                            IsDeleted = false,
                            ModifiedDateTime = province.LastUpdateDateTime,
                            Type = MasterDataType.Province
                        };
                        result.Add(p);

                        await _repository.CreateEntityAsync(p);
                        _result.Created++;
                        continue;
                    }

                    result.Add(p);
                    if (p.Thai == province.ProvinceNameThai &&
                        p.English == province.ProvinceNameEnglish &&
                        p.ModifiedDateTime == province.LastUpdateDateTime)
                    {
                        _result.Unchanged++;
                        continue;
                    }

                    p.Thai = province.ProvinceNameThai;
                    p.English = province.ProvinceNameEnglish;
                    p.ModifiedDateTime = province.LastUpdateDateTime;
                    await _repository.UpdateEntityAsync(p);
                    _result.Updated++;
                }
                catch (Exception e)
                {
                    _result.Reasons.Add(new
                    {
                        line = _currentLine,
                        reason = e.Message
                    });
                }
                finally
                {
                    _currentLine++;
                }
            }

            return result;
        }

        private async Task<List<Domain.Models.Verification.MasterData.MasterData>> UpsertDistrictAsync(Domain.Models.Verification.MasterData.MasterData parent, List<FileTemplate> data, CancellationToken token)
        {
            var query = await _repository.QueryDefinitionAsync(e => e.Where(f => f.Type == MasterDataType.District && f.ParentIds.Contains(parent.Id)), token);
            var currentDistrict = query.ToDictionary(k => k.Code);
            var result = new List<Domain.Models.Verification.MasterData.MasterData>();
            var parents = new List<string> { parent.Id };
            foreach (var district in data)
            {
                try
                {
                    if (!currentDistrict.TryGetValue(district.LocationCode, out var d))
                    {
                        d = new Domain.Models.Verification.MasterData.MasterData
                        {
                            Code = district.LocationCode,
                            CreatedDateTime = _dateTimeProvider.UtcNow,
                            English = district.DistrictNameEnglish,
                            Thai = district.DistrictNameThai,
                            Id = Guid.NewGuid().ToString("N"),
                            IsDeleted = false,
                            ModifiedDateTime = district.LastUpdateDateTime,
                            Type = MasterDataType.District,
                            ParentIds = parents
                        };
                        result.Add(d);
                        await _repository.CreateEntityAsync(d);
                        _result.Created++;
                        continue;
                    }

                    result.Add(d);
                    if (d.Thai == district.DistrictNameThai &&
                        d.English == district.DistrictNameEnglish &&
                        d.ModifiedDateTime == district.LastUpdateDateTime)
                    {
                        _result.Unchanged++;
                        continue;
                    }

                    d.Thai = district.DistrictNameThai;
                    d.English = district.DistrictNameEnglish;
                    d.ModifiedDateTime = district.LastUpdateDateTime;
                    await _repository.UpdateEntityAsync(d);
                    _result.Updated++;
                }
                catch (Exception e)
                {
                    _result.Reasons.Add(new
                    {
                        line = _currentLine,
                        reason = e.Message
                    });
                }
                finally
                {
                    _currentLine++;
                }
            }

            return result;
        }

        private async Task UpsertSubDistrictAsync(Domain.Models.Verification.MasterData.MasterData parent, List<FileTemplate> data, CancellationToken token)
        {
            var query = await _subDistrictRepository.QueryDefinitionAsync(e => e.Where(f => f.Type == MasterDataType.SubDistrict && f.ParentIds.Contains(parent.Id)), token);
            var currentSubDistrict = query.ToDictionary(k => k.Code);
            var parents = new List<string> { parent.Id };
            foreach (var subDistrict in data)
            {
                try
                {
                    if (!currentSubDistrict.TryGetValue(subDistrict.LocationCode, out var s))
                    {
                        s = new SubDistrictMasterData
                        {
                            ParentIds = parents,
                            Thai = subDistrict.SubDistrictNameThai,
                            English = subDistrict.SubDistrictNameEnglish,
                            IsDeleted = false,
                            Code = subDistrict.LocationCode,
                            Id = Guid.NewGuid().ToString("N"),
                            ModifiedDateTime = subDistrict.LastUpdateDateTime,
                            Type = MasterDataType.SubDistrict,
                            CreatedDateTime = _dateTimeProvider.UtcNow,
                            PostalCode = subDistrict.PostalCode
                        };
                        await _subDistrictRepository.CreateEntityAsync(s);
                        _result.Created++;
                        continue;
                    }

                    if (s.Thai == subDistrict.SubDistrictNameThai &&
                        s.English == subDistrict.SubDistrictNameEnglish &&
                        s.PostalCode == subDistrict.PostalCode &&
                        s.ModifiedDateTime == subDistrict.LastUpdateDateTime)
                    {
                        _result.Unchanged++;
                        continue;
                    }

                    s.Thai = subDistrict.SubDistrictNameThai;
                    s.English = subDistrict.SubDistrictNameEnglish;
                    s.PostalCode = subDistrict.PostalCode;
                    await _subDistrictRepository.UpdateEntityAsync(s);
                    _result.Updated++;
                }
                catch (Exception e)
                {
                    _result.Reasons.Add(new
                    {
                        line = _currentLine,
                        reason = e.Message
                    });
                }
                finally
                {
                    _currentLine++;
                }
            }
        }
    }

    internal class FileTemplate
    {
        [Name("location_code")]
        [TypeConverter(typeof(TrimContentConverter))]
        public string LocationCode { get; set; }
        [Name("location_region_code")]
        [TypeConverter(typeof(TrimContentConverter))]
        public string RegionCode { get; set; }
        [Name("province_name_th")]
        [TypeConverter(typeof(LocationPrefixConverter))]
        public string ProvinceNameThai { get; set; }
        [Name("province_name_en")]
        [TypeConverter(typeof(TrimContentConverter))]
        public string ProvinceNameEnglish { get; set; }
        [Name("district_name_th")]
        [TypeConverter(typeof(LocationPrefixConverter))]
        public string DistrictNameThai { get; set; }
        [Name("district_name_en")]
        [TypeConverter(typeof(TrimContentConverter))]
        public string DistrictNameEnglish { get; set; }
        [Name("sub_district_name_th")]
        [TypeConverter(typeof(LocationPrefixConverter))]
        public string SubDistrictNameThai { get; set; }
        [Name("sub_district_name_en")]
        [TypeConverter(typeof(TrimContentConverter))]
        public string SubDistrictNameEnglish { get; set; }
        [Name("post_code")]
        [TypeConverter(typeof(TrimContentConverter))]
        public string PostalCode { get; set; }
        [Name("last_upd_date")]
        public DateTime LastUpdateDateTime { get; set; }
    }
}

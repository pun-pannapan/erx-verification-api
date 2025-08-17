using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using MediatR;
using Serilog;
using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Address = Erx.Verification.Application.Kyc.Shared.Models.Address;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetOccupationQuery
{
    public class GetOccupationQuery : KycApplicationRequest, IRequest<GetOccupationQueryResult>
    {
    }

    internal class GetOccupationQueryHandler : IRequestHandler<GetOccupationQuery, GetOccupationQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _masterDataRepository;
        private readonly IMasterDataRepository<SubDistrictMasterData> _subDistrictRepository;
        private readonly IMasterDataRepository<CountryMasterData> _countryRepository;
        private readonly ILogger _logger;

        public GetOccupationQueryHandler(
            IVerificationRepository<KycApplication> repository,
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository,
            IMasterDataRepository<SubDistrictMasterData> subDistrictRepository,
            IMasterDataRepository<CountryMasterData> countryRepository,
            ILogger logger)
        {
            _repository = repository;
            _masterDataRepository = masterDataRepository;
            _subDistrictRepository = subDistrictRepository;
            _countryRepository = countryRepository;
            _logger = logger;
        }

        public async Task<GetOccupationQueryResult> Handle(GetOccupationQuery request,
            CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId);

            var companyAddress = new Address();
            companyAddress = null;

            if (application.Occupation?.CompanyAddress != null)
            {
                companyAddress = CreateAddress(application.Occupation.CompanyAddress);
            }
            else if (application.IdentityThirdParty?.Ndid?.CustomerInfo?.OfficeAddress?.OfficeStreetAddress1 != null)
            {
                companyAddress = await CreateAddressFromOfficeInfo(application.IdentityThirdParty.Ndid.CustomerInfo.OfficeAddress, cancellationToken);
            }

            var occupation = application.Occupation;
            string companyName = string.Empty;

            if (occupation != null)
            {
                if (!string.IsNullOrEmpty(occupation.CompanyName))
                {
                    companyName = occupation.CompanyName;
                }
                else if (!string.IsNullOrEmpty(application.IdentityThirdParty?.Ndid?.CustomerInfo?.CustomerOccupation?.OfficeName))
                {
                    companyName = application.IdentityThirdParty.Ndid.CustomerInfo.CustomerOccupation.OfficeName;
                }
            }

            if (application.Occupation is null)
            {
                companyName = !string.IsNullOrEmpty(application.IdentityThirdParty?.Ndid?.CustomerInfo?.CustomerOccupation?.OfficeName)
                    ? application.IdentityThirdParty.Ndid.CustomerInfo.CustomerOccupation.OfficeName
                    : string.Empty;

                var occupationQueryResult = new GetOccupationQueryResult
                {
                    CurrentAddress = CreateAddress(application.Address?.Current),
                    HouseRegisteredAddress = CreateAddress(application.Address?.HouseRegisteredAddress),
                    CompanyAddress = companyAddress,
                    CompanyName = companyName
                };

                
                if (application.IdentityThirdParty?.Ndid?.CustomerInfo != null)
                {
                    var customerInfo = application.IdentityThirdParty.Ndid.CustomerInfo;
                    //set OccupationId and OccupationDescription
                    if (customerInfo.CustomerOccupation != null)
                    {
                        var occ = await _masterDataRepository.GetEntityByNameAsync(customerInfo.CustomerOccupation.IdpSpecificOccupationDesc, MasterDataType.Occupation);
                        if (occ != null && !occ.IsDeleted)
                        {
                            if (occ.Thai.Trim().Equals(customerInfo.CustomerOccupation.IdpSpecificOccupationDesc.Trim()))
                            {
                                occupationQueryResult.OccupationId = occ.Id;
                                occupationQueryResult.OccupationDescription = customerInfo.CustomerOccupation.IdpSpecificOccupationDesc;
                            }
                        }
                        else
                        {
                            var occOther = await _masterDataRepository.GetEntityByNameAsync("Other", MasterDataType.Occupation);
                            occupationQueryResult.OccupationId = occOther.Id;
                            occupationQueryResult.OccupationDescription = customerInfo.CustomerOccupation.IdpSpecificOccupationDesc;
                        }
                    }

                    //set SourceOfIncomeCountryId, sourceOfIncomeId, sourceOfIncomeDescription
                    if (customerInfo.CustomerContact != null)
                    {
                        var country = await GetEntityCountryByCountryShortNameAsync(customerInfo.CustomerContact.Nationality, MasterDataType.Country);
                        if (country != null && !country.IsDeleted)
                        {
                            if (country.CountryShortName.Trim().ToUpper().Equals(customerInfo.CustomerContact.Nationality.Trim().ToUpper()))
                            {
                                occupationQueryResult.SourceOfIncomeCountryId = country.Id;
                            }
                        }

                        string idIncomeRange = await GetIdForNumberString(customerInfo.CustomerContact.Income ?? string.Empty);
                        if (!string.IsNullOrEmpty(idIncomeRange))
                            occupationQueryResult.IncomeRangeId = idIncomeRange;
                    }
                }

                return occupationQueryResult;
            }

            var result = new GetOccupationQueryResult
            {
                BusinessTypeDescription = occupation.BusinessType?.Description,
                BusinessTypeId = occupation.BusinessType?.Id,
                CurrentAddress = CreateAddress(application.Address?.Current),
                HouseRegisteredAddress = CreateAddress(application.Address?.HouseRegisteredAddress),
                CompanyAddress = companyAddress,
                EducationLevelId = occupation.EducationLevel?.Id,
                IncomeRangeId = occupation.IncomeInformation?.IncomeRange?.Id,
                JobTitleDescription = occupation.JobTitle?.Description,
                JobTitleId = occupation.JobTitle?.Id,
                OccupationDescription = occupation.Occupation?.Description,
                OccupationId = occupation.Occupation?.Id,
                SourceOfIncomeCountryId = occupation.IncomeInformation?.Country?.Id,
                SourceOfIncomeDescription = occupation.IncomeInformation?.SourceOfIncome?.Description,
                SourceOfIncomeId = occupation.IncomeInformation?.SourceOfIncome?.Id,
                CompanyName = companyName,
                InvestmentObjectiveId = occupation.InvestmentObjective?.Id,
                InvestmentObjectiveDescription = occupation.InvestmentObjective?.Description
            };

            return result;
        }

        public async Task<CountryMasterData> GetEntityCountryByCountryShortNameAsync(string countryShortName, MasterDataType type, TimeSpan? expiry = null, CancellationToken token = default)
        {
            var query = await _countryRepository.QueryDefinitionAsync(e => e.Where(f => f.Type == type && f.CountryShortName.Equals(countryShortName)), token);
            var result = query.FirstOrDefault();
            return result;
        }

        private async Task<string> GetIdForNumberString(string numberString, CancellationToken token = default)
        {
            string result = string.Empty;
            int numberIncomeRange = 0;
            string incomeRangeStr = string.Empty;
            numberString = numberString.Replace(",", "");

            var incomeRanges = await _masterDataRepository.QueryDefinitionAsync(e => e.Where(f => f.Type == MasterDataType.IncomeRange), token);
            var incomeRangeList = incomeRanges.ToList();
            // Parse the number string to an integer
            bool isOk = int.TryParse(numberString, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number);
            if (!isOk)
            {
                var notSpecified = incomeRangeList.Where(w => w.English.Equals("Not specified")).FirstOrDefault();
                return notSpecified.Id;
            }

            foreach (var incomeRange in incomeRangeList)
            {
                incomeRangeStr = incomeRange.English;
                if (incomeRangeStr.StartsWith("Below") && incomeRangeStr.EndsWith("THB"))
                {
                    incomeRangeStr = incomeRangeStr.Replace("Below", "");
                    incomeRangeStr = incomeRangeStr.Replace("THB", "");
                    incomeRangeStr = incomeRangeStr.Replace(",", "");

                    int.TryParse(incomeRangeStr, NumberStyles.Integer, CultureInfo.InvariantCulture, out numberIncomeRange);
                    if (number <= numberIncomeRange)
                    {
                        return incomeRange.Id; // "Below 25,000 THB"
                    }
                }
                else if (incomeRangeStr.StartsWith("Above") && incomeRangeStr.EndsWith("THB"))
                {
                    incomeRangeStr = incomeRangeStr.Replace("Above", "");
                    incomeRangeStr = incomeRangeStr.Replace("THB", "");
                    incomeRangeStr = incomeRangeStr.Replace(",", "");

                    int.TryParse(incomeRangeStr, NumberStyles.Integer, CultureInfo.InvariantCulture, out numberIncomeRange);
                    if (number >= numberIncomeRange)
                    {
                        return incomeRange.Id; // "Above 2,000,001 THB"
                    }
                }
                else
                {
                    (int lowerBound, int upperBound) = GetBoundsFromRangeString(incomeRangeStr);
                    if (number >= lowerBound && number <= upperBound)
                    {
                        return incomeRange.Id;
                    }
                }             
            }
            return result;
        }

        private static (int, int) GetBoundsFromRangeString(string rangeString)
        {
            rangeString = rangeString.Replace("THB", "").Trim();
            string[] bounds = rangeString.Split('-');

            if (bounds.Length == 2)
            {
                string lowerBoundString = bounds[0].Replace(",", "").Trim();
                string upperBoundString = bounds[1].Replace(",", "").Trim();

                if (int.TryParse(lowerBoundString, NumberStyles.Integer, CultureInfo.InvariantCulture, out int lowerBound) &&
                    int.TryParse(upperBoundString, NumberStyles.Integer, CultureInfo.InvariantCulture, out int upperBound))
                {
                    return (lowerBound, upperBound);
                }
            }

            return (-1, -1);
        }

        private static Address CreateAddress(AddressInformation address)
        {
            if (address is null) return default;
            return new Address
            {
                ProvinceId = address.ThailandAddress?.Province?.Id,
                DistrictId = address.ThailandAddress?.District?.Id,
                SubDistrictId = address.ThailandAddress?.SubDistrict?.Id,
                Address1 = address.ThailandAddress?.Address1 ?? address.ForeignAddress?.Address1,
                Address2 = address.ThailandAddress?.Address2 ?? address.ForeignAddress?.Address2,
                AddressNumber = address?.ThailandAddress?.AddressNumber ?? address.ForeignAddress?.AddressNumber,
                CountryId = address.Country?.Id,
                PostalCode = address.ThailandAddress?.SubDistrict?.PostalCode ?? address.ForeignAddress?.PostalCode,
                City = address.ForeignAddress?.City,
                StateProvince = address.ForeignAddress?.State
            };
        }

        private async Task<Address> CreateAddressFromOfficeInfo(OfficeAddress officeAddress, CancellationToken cancellationToken)
        {
            var provinceName = officeAddress?.OfficeAddressProvince;
            var districtName = officeAddress?.OfficeAddressDistrict;
            var subDistrictName = officeAddress?.OfficeAddressSubdistrict;
            var countryName = officeAddress?.OfficeAddressCountry;

            if (provinceName == "กรุงเทพ")
            {
                provinceName = "กรุงเทพมหานคร";
            }

            var province = !string.IsNullOrEmpty(provinceName)
                ? await _masterDataRepository.GetEntityByNameAsync(provinceName.Trim(), MasterDataType.Province)
                : null;
            if (province != null)
            {
                _logger.Information("Province found: {ProvinceId} - {ProvinceName}", province.Id, province.Thai);
            }
            else
            {
                _logger.Information("Province not found for name: {ProvinceName}", provinceName);
            }

            Domain.Models.Verification.MasterData.MasterData district = null;
            SubDistrictMasterData subDistrict = null;

            if (province != null && !string.IsNullOrEmpty(districtName))
            {
                var districts = await _masterDataRepository.GetChildrenAsync(province.Id, MasterDataType.District);
                district = districts.FirstOrDefault(e => e.English.ToLowerInvariant().Trim().Contains(districtName.ToLowerInvariant().Trim()) ||
                               e.Thai.ToLowerInvariant().Trim().Contains(districtName.ToLowerInvariant().Trim()));
                if (district != null)
                {
                    _logger.Information("District found: {DistrictId} - {DistrictName}", district.Id, district.Thai);
                }
                else
                {
                    _logger.Information("District not found for name: {DistrictName}", districtName);
                }
            }

            if (district != null && !string.IsNullOrEmpty(subDistrictName))
            {
                var subDistricts = await _subDistrictRepository.GetChildrenAsync(district.Id, MasterDataType.SubDistrict);
                subDistrict = subDistricts.FirstOrDefault(e => e.English.ToLowerInvariant().Trim().Contains(subDistrictName.ToLowerInvariant().Trim()) ||
                                  e.Thai.ToLowerInvariant().Trim().Contains(subDistrictName.ToLowerInvariant().Trim()));
                if (subDistrict != null)
                {
                    _logger.Information("SubDistrict found: {SubDistrictId} - {SubDistrictName}", subDistrict.Id, subDistrict.Thai);
                }
                else
                {
                    _logger.Information("SubDistrict not found for name: {SubDistrictName}", subDistrictName);
                }
            }

            if (countryName == "TH")
            {
                countryName = "Thailand";
            }

            var country = !string.IsNullOrEmpty(countryName)
                ? await _masterDataRepository.GetEntityByNameAsync(countryName.Trim(), MasterDataType.Country)
                : await _masterDataRepository.GetEntityByCodeAsync(countryName.Trim(), MasterDataType.Country);

            if (country != null)
            {
                _logger.Information("Country found: {CountryId} - {CountryName}", country.Id, country.Thai);
            }
            else
            {
                _logger.Information("Country not found for name or code: {CountryNameOrCode}", countryName);
            }

            var addressNumber = string.IsNullOrEmpty(officeAddress?.OfficeAddressNumber) ? officeAddress?.OfficeStreetAddress1 : officeAddress?.OfficeAddressNumber;
            var address1 = string.IsNullOrEmpty(officeAddress?.OfficeAddressNumber) ? officeAddress?.OfficeStreetAddress2 : officeAddress?.OfficeStreetAddress1;
            var address2 = string.IsNullOrEmpty(officeAddress?.OfficeAddressNumber) ? null : officeAddress?.OfficeStreetAddress2;

            return new Address
            {
                ProvinceId = province?.Id,
                DistrictId = district?.Id,
                SubDistrictId = subDistrict?.Id,
                Address1 = address1,
                Address2 = address2,
                AddressNumber = addressNumber,
                CountryId = country?.Id,
                PostalCode = officeAddress?.OfficeAddressZipcode,
                City = null,
                StateProvince = null
            };
        }
    }
}

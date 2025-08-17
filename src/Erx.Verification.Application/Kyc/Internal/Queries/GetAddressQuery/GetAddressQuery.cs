using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using MediatR;
using Serilog;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Address = Erx.Verification.Application.Kyc.Shared.Models.Address;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetAddressQuery
{
    public class GetAddressQuery : KycApplicationRequest, IRequest<GetAddressQueryResult>
    {
    }

    internal class GetAddressQueryHandler : IRequestHandler<GetAddressQuery, GetAddressQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _masterDataRepository;
        private readonly IMasterDataRepository<SubDistrictMasterData> _subDistrictRepository;
        private readonly ILogger _logger;

        public GetAddressQueryHandler(
            IVerificationRepository<KycApplication> repository,
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository,
            IMasterDataRepository<SubDistrictMasterData> subDistrictRepository,
            ILogger logger)
        {
            _repository = repository;
            _masterDataRepository = masterDataRepository;
            _subDistrictRepository = subDistrictRepository;
            _logger = logger;
        }

        public async Task<GetAddressQueryResult> Handle(GetAddressQuery request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId);

            // Check if application.Address and other addresses are null
            if (application?.Address?.HouseRegisteredAddress is null &&
                application?.Address?.Current is null &&
                application?.IdentityThirdParty?.Ndid?.CustomerInfo?.CustomerAddressIdCard is null &&
                application?.IdentityThirdParty?.Ndid?.CustomerInfo?.CustomerAddressContact is null &&
                application?.NationalIdCard?.OcrFront is null)
            {
                return new GetAddressQueryResult();
            }

            var currentAddress = new Address();
            currentAddress = null;
            if (application.Address?.Current != null)
            {
                currentAddress = CreateAddress(application.Address?.Current);
            }
            else if (application.IdentityThirdParty?.Ndid?.CustomerInfo?.CustomerAddressContact?.ContactStreetAddress1 != null)
            {
                currentAddress = await CreateContactAddressFromCustomerInfo(application.IdentityThirdParty.Ndid.CustomerInfo.CustomerAddressContact, cancellationToken);
            }

            var registeredAddress = new Address();
            registeredAddress = null;

            if (application.Address?.HouseRegisteredAddress != null)
            {
                registeredAddress = CreateAddress(application.Address?.HouseRegisteredAddress);
            }
            else if(application.NationalIdCard?.OcrFront != null)
            {
                //this is convert ocr text to object
                var addressInformation = await ConvertOcrFrontToAddressInformation(application.NationalIdCard?.OcrFront);
                //this is convert from ocr object to result object
                registeredAddress = await CreateAddressFromCustomerInfo(addressInformation, cancellationToken);
            }
            else if (application.IdentityThirdParty.Ndid.CustomerInfo.CustomerAddressIdCard != null)
            {
                registeredAddress = await CreateAddressFromCustomerInfo(application.IdentityThirdParty.Ndid.CustomerInfo.CustomerAddressIdCard, cancellationToken);
            }
             
                return new GetAddressQueryResult
            {
                CurrentAddress = currentAddress,
                HouseRegisteredAddress = registeredAddress
            };
        }

        private async Task<CustomerAddress> ConvertOcrFrontToAddressInformation(OcrThailandIdCardFrontResult ocrFront)
        {
            var addressOcr = GetCustomerAddressFromOcr(ocrFront.AddressTh);
            var subdistrictName = addressOcr.IdCardAddressSubdistrict;
            var subdistrict = new SubDistrictMasterData() { PostalCode = null };
            if (!string.IsNullOrEmpty(subdistrictName))
            {
                subdistrict = await _subDistrictRepository.GetEntityByNameAsync(subdistrictName, MasterDataType.SubDistrict);
            }
            addressOcr.IdCardAddressZipcode = subdistrict?.PostalCode;

            return addressOcr;
        }

        private CustomerAddress GetCustomerAddressFromOcr(string address)
        {
            // First pattern to capture Address1, Address2, Subdistrict, District, and Province
            string firstPattern = @"(?<Address1>.*?)\s*(?<Address2>(ถ\.|ถนน)[^ ]+)?\s+(?<Subdistrict>(?:ต\.|ตำบล)\s?[ก-๙]+|แขวง\s?[ก-๙]+)\s+(?<District>(?:อ\.|อำเภอ)\s?[ก-๙]+|เขต\s?[ก-๙]+)\s+(?<Province>(?:จ\.|จังหวัด)\s?.+|กรุงเทพมหานคร)";

            var firstMatch = Regex.Match(address, firstPattern);

            string address1 = firstMatch.Groups["Address1"].Value.Trim();
            string address2 = firstMatch.Groups["Address2"].Value;
            string subdistrict = firstMatch.Groups["Subdistrict"].Value;
            string district = firstMatch.Groups["District"].Value;
            string province = firstMatch.Groups["Province"].Value;

            // Second pattern to capture AddressNumber and the remaining part of Address1
            string secondPattern = @"(?<AddressNumber>\d+\/?\d*)\s*(?<Address1>.*)";
            var secondMatch = Regex.Match(address1, secondPattern);

            string addressNumber = secondMatch.Groups["AddressNumber"].Value;
            address1 = secondMatch.Groups["Address1"].Value;

            // Check if Address1 is empty or blank and Address2 is not empty
            if (string.IsNullOrWhiteSpace(address1) && !string.IsNullOrWhiteSpace(address2))
            {
                address1 = address2;
                address2 = null;
            }

            var customerAddress = new CustomerAddress
            {
                IdCardStreetAddress1 = address1,
                IdCardStreetAddress2 = address2,
                IdCardAddressSubdistrict = subdistrict != null ?
                                           subdistrict
                                           .Replace("ต.", string.Empty)
                                           .Replace("ตำบล", string.Empty)
                                           .Replace("แขวง", string.Empty)
                                           .Trim() : null,
                IdCardAddressDistrict = district != null ?
                                        district
                                        .Replace("อ.", string.Empty)
                                        .Replace("อำเภอ", string.Empty)
                                        .Replace("เขต", string.Empty)
                                        .Trim() : null,
                IdCardAddressProvince = province != null ?
                                        province
                                        .Replace("จ.", string.Empty)
                                        .Replace("จังหวัด", string.Empty)
                                        .Trim() : null,
                IdCardAddressZipcode = null,
                IdCardAddressCountry = "TH",
                IdCardAddressFull = address,
                IdCardAddressNumber = addressNumber
            };
            return customerAddress;
        }

        private static Address CreateAddress(AddressInformation address)
        {
            return new Address
            {
                ProvinceId = address?.ThailandAddress?.Province?.Id,
                DistrictId = address?.ThailandAddress?.District?.Id,
                SubDistrictId = address?.ThailandAddress?.SubDistrict?.Id,
                Address1 = address?.ThailandAddress?.Address1 ?? address?.ForeignAddress?.Address1,
                Address2 = address?.ThailandAddress?.Address2 ?? address?.ForeignAddress?.Address2,
                AddressNumber = address?.ThailandAddress?.AddressNumber ?? address?.ForeignAddress?.AddressNumber,
                CountryId = address?.Country?.Id,
                PostalCode = address?.ThailandAddress?.SubDistrict?.PostalCode ?? address?.ForeignAddress?.PostalCode,
                City = address?.ForeignAddress?.City,
                StateProvince = address?.ForeignAddress?.State
            };
        }

        private async Task<Address> CreateAddressFromCustomerInfo(CustomerAddress customerAddress, CancellationToken cancellationToken)
        {
            var provinceName = customerAddress?.IdCardAddressProvince;
            var districtName = customerAddress?.IdCardAddressDistrict;
            var subDistrictName = customerAddress?.IdCardAddressSubdistrict;
            var countryName = customerAddress?.IdCardAddressCountry;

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

            var addressNumber = string.IsNullOrEmpty(customerAddress?.IdCardAddressNumber) ? customerAddress?.IdCardStreetAddress1 : customerAddress?.IdCardAddressNumber;
            var address1 = string.IsNullOrEmpty(customerAddress?.IdCardAddressNumber) ? customerAddress?.IdCardStreetAddress2 : customerAddress?.IdCardStreetAddress1;
            var address2 = string.IsNullOrEmpty(customerAddress?.IdCardAddressNumber) ? null : customerAddress?.IdCardStreetAddress2;

            return new Address
            {
                ProvinceId = province?.Id,
                DistrictId = district?.Id,
                SubDistrictId = subDistrict?.Id,
                Address1 = address1,
                Address2 = address2,
                AddressNumber = addressNumber,
                CountryId = country?.Id,
                PostalCode = customerAddress?.IdCardAddressZipcode,
                City = null,
                StateProvince = null
            };
        }

        private async Task<Address> CreateContactAddressFromCustomerInfo(CustomerContactAddress customerAddress, CancellationToken cancellationToken)
        {
            var provinceName = customerAddress?.ContactAddressProvince;
            var districtName = customerAddress?.ContactAddressDistrict;
            var subDistrictName = customerAddress?.ContactAddressSubdistrict;
            var countryName = customerAddress?.ContactAddressCountry;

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

            var addressNumber = string.IsNullOrEmpty(customerAddress?.ContactAddressNumber) ? customerAddress?.ContactStreetAddress1 : customerAddress?.ContactAddressNumber;
            var address1 = string.IsNullOrEmpty(customerAddress?.ContactAddressNumber) ? customerAddress?.ContactStreetAddress2 : customerAddress?.ContactStreetAddress1;
            var address2 = string.IsNullOrEmpty(customerAddress?.ContactAddressNumber) ? null : customerAddress?.ContactStreetAddress2;

            return new Address
            {
                ProvinceId = province?.Id,
                DistrictId = district?.Id,
                SubDistrictId = subDistrict?.Id,
                Address1 = address1,
                Address2 = address2,
                AddressNumber = addressNumber,
                CountryId = country?.Id,
                PostalCode = customerAddress?.ContactAddressZipcode,
                City = null,
                StateProvince = null
            };
        }
    }
}

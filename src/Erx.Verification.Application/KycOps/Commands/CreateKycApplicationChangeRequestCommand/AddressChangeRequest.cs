using Erx.Verification.Application.Kyc.Shared.Interfaces;

namespace Erx.Verification.Application.KycOps.Commands.CreateKycApplicationChangeRequestCommand
{
    public class AddressChangeRequest : IAddress
    {
        public string CountryId { get; set; }
        public string ProvinceId { get; set; }
        public string DistrictId { get; set; }
        public string SubDistrictId { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string AddressNumber { get; set; }
        public string City { get; set; }
        public string StateProvince { get; set; }
        public string PostalCode { get; set; }
    }
}

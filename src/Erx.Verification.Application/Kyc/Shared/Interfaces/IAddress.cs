namespace Erx.Verification.Application.Kyc.Shared.Interfaces
{
    public interface IAddress
    {
        string CountryId { get; set; }
        string Address1 { get; set; }
        string Address2 { get; set; }
        string AddressNumber { get; set; }
        string ProvinceId { get; set; }
        string DistrictId { get; set; }
        string SubDistrictId { get; set; }
        string City { get; set; }
        string StateProvince { get; set; }
        string PostalCode { get; set; }
    }
}

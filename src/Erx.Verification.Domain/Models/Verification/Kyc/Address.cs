using Erx.Verification.Domain.Models.Verification.MasterData;

namespace Erx.Verification.Domain.Models.Verification.Kyc
{
    public class Address
    {
        public AddressInformation Current { get; set; }
        public AddressInformation HouseRegisteredAddress { get; set; }
    }

    public class AddressInformation
    {
        public CountryMasterData Country { get; set; }
        public ThailandAddress ThailandAddress { get; set; }
        public ForeignAddress ForeignAddress { get; set; }
    }

    public class ThailandAddress
    {
        public string AddressNumber { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public MasterData.MasterData Province { get; set; }
        public MasterData.MasterData District { get; set; }
        public SubDistrictMasterData SubDistrict { get; set; }
    }

    public class ForeignAddress
    {
        public string AddressNumber { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
    }
}

using Erx.Verification.Application.Kyc.Shared.Models;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetAddressQuery
{
    public class GetAddressQueryResult
    {
        public Address HouseRegisteredAddress { get; set; }
        public Address CurrentAddress { get; set; }
    }
}

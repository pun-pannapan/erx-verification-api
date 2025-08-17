using Erx.Verification.Domain.Enums;
using System.Collections.Generic;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetOtherDocumentQuery
{
    public class GetOtherDocumentQueryResult
    {
        public NfcReaderStatus Status { get; set; }
        public List<PassportDocument> Documents { get; set; }
    }

    public class PassportDocument
    {
        public string ImageUrl { get; set; }
        public object Document { get; set; }
    }

}

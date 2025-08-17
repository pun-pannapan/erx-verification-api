using System.Collections.Generic;

namespace Erx.Verification.Domain.Models.Verification.PassportValidateList
{
    public class PassportValidateUnit
    {
        public string ApplicationId { get; set; }
        public string InvestorId { get; set; }
        public object Nationality { get; set; }
        public object PrimaryIdentificationNumber { get; set; }
        public string OktaId { get; set; }
        public string EmailAddress { get; set; }
        public string AccountStatus { get; set; }
        public Kyc.Passport Passport { get; set; }
        public Passport NfcPassport { get; set; }
        public List<Document> OtherDocuments { get; set; }
    }
}

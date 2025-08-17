using ERX.Axis.Data;
using System;
namespace Erx.Verification.Domain.DataTransferObjects
{
    public class ApproveUpgradeModel
    {
        public string Title { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string SurrName { get; set; }
        public string Nationality { get; set; }
        //Country of resident
        public string Country { get; set; }
        public string DateOfBirth { get; set; }
        public string PassportDateofExpiry { get; set; }
        public string PassportNumber { get; set; }
        public string IdentifyNumber { get; set; }
        public string TitleTh { get; set; }
        public string FirstNameTh { get; set; }
        public string MiddleNameTh { get; set; }
        public string SurrNameTh { get; set; }
        public string LaserId { get; set; }
        public string IdDateofExpiry { get; set; }
    }
}

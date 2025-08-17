using System;
using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.Models.Verification.Kyc
{
    public class Fatca
    {
        public bool? IsUsCitizen { get; set; }
        public bool? IsPermanentResident { get; set; }
        public bool? IsUsTaxPayer { get; set; }
        public bool? IsSurrenderedCitizenship { get; set; }

        public bool? IsAcceptedTermsAndConditions { get; set; }
        public DateTime AcceptedTermsAndConditionDateTime { get; set; }

        public string W9ReferenceId { get; set; }
        public string W8BenReferenceId { get; set; }
        public string SurrenderCitizenshipReferenceId { get; set; }

        public bool IsW9Verified { get; set; }
        public bool IsW8Verified { get; set; }
        public bool IsSurrenderCitizenshipVerified { get; set; }

        [Newtonsoft.Json.JsonIgnore]
        [JsonIgnore]
        public bool IsVerified
        {
            get
            {
                if (!IsUsCitizen.HasValue ||
                    !IsPermanentResident.HasValue ||
                    !IsUsTaxPayer.HasValue ||
                    !IsSurrenderedCitizenship.HasValue)
                    return false;

                if (!IsUsCitizen.Value &&
                    !IsPermanentResident.Value &&
                    !IsUsTaxPayer.Value &&
                    !IsSurrenderedCitizenship.Value &&
                    (IsW9Verified ||
                     IsW8Verified ||
                     IsSurrenderCitizenshipVerified))
                    return false;

                if (!IsUsCitizen.Value &&
                    !IsPermanentResident.Value &&
                    !IsUsTaxPayer.Value &&
                    !IsSurrenderedCitizenship.Value)
                    return true;

                if (IsUsCitizen.Value && IsW9Verified &&
                    !IsPermanentResident.Value &&
                    !IsUsTaxPayer.Value &&
                    !IsSurrenderedCitizenship.Value &&
                    !IsW8Verified &&
                    !IsSurrenderCitizenshipVerified)
                    return true;

                if (IsPermanentResident.Value && IsW9Verified &&
                    !IsUsCitizen.Value &&
                    !IsUsTaxPayer.Value &&
                    !IsSurrenderedCitizenship.Value &&
                    !IsW8Verified &&
                    !IsSurrenderCitizenshipVerified)
                    return true;

                if (IsUsTaxPayer.Value && IsW9Verified &&
                    !IsUsCitizen.Value &&
                    !IsPermanentResident.Value &&
                    !IsSurrenderedCitizenship.Value &&
                    !IsW8Verified &&
                    !IsSurrenderCitizenshipVerified)
                    return true;

                if (IsSurrenderedCitizenship.Value && IsW8Verified && IsSurrenderCitizenshipVerified &&
                    !IsUsCitizen.Value &&
                    !IsPermanentResident.Value &&
                    !IsUsTaxPayer.Value &&
                    !IsW9Verified)
                    return true;

                return false;
            }
        }
    }
}

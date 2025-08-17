using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Erx.Verification.Domain.Models.Verification.Kyc
{
    public class IdentityThirdParty
    {
        public Ndid Ndid { get; set; }
    }

    public class Ndid
    {
        //use Ticks relate with TransactionDateTime
        public string ReferenceId { get; set; }

        [JsonPropertyName("erxReferenceId")]
        public string? ERXReferenceId { get; set; }
        public bool IsAcceptedNdidTermsAndConditions { get; set; } = false;
        public DateTime? AcceptedNdidTermsAndConditionDateTime { get; set; }
        public Idp Idp { get; set; }
        public string NameSpace { get; set; }
        public string Identifier { get; set; }
        public string RequestId { get; set; }
        public NdidMessage RequestMessage { get; set; }
        //NdidStatusCode
        public int Status { get; set; }
        public string? StatusNameDisplay { get; set; }
        //NdidStatus
        public string StatusName { get; set; }
        //NdidStatus
        public string StatusNdid { get; set; }
        public DateTime? TransactionDateTime { get; set; }
        public string InternalRpRequestId { get; set; }
        public NdidMessage? ErrorMessage { get; set; }
        public string VerifyBy { get; set; }
        public List<string>? AsIdList { get; set; }
        public List<string>? CustomerInfoList { get; set; }
        public CustomerInfo? CustomerInfo { get; set; }
        public List<NdidRequestDetail>? RequestDetails { get; set; } = new List<NdidRequestDetail>();
    }

    public class NdidRequestDetail
    {
        public string RequestType { get; set; }
        public string RequestId { get; set; }
        public string? StatusNdid { get; set; }
        public bool? Closed { get; set; }
        public bool? TimedOut { get; set; }
        public DateTime? TransactionDateTime { get; set; }
        public int? ErrorCode { get; set; }
        public string? ErrorMessage { get; set; }
    }


    public class NdidMessage
    {
        public string Th { get; set; }
        public string En { get; set; }
    }

    public class CustomerInfo
    {
        [JsonPropertyName("customer_info_th")]
        public CustomerInfoTh? CustomerInfoTh { get; set; }

        [JsonPropertyName("customer_info_en")]
        public CustomerInfoEn? CustomerInfoEn { get; set; }

        [JsonPropertyName("birth_date")]
        public string? BirthDate { get; set; }

        [JsonPropertyName("identifier")]
        public Identifier? Identifier { get; set; }

        [JsonPropertyName("customer_address_id_card")]
        public CustomerAddress? CustomerAddressIdCard { get; set; }

        [JsonPropertyName("customer_address_contact")]
        public CustomerContactAddress? CustomerAddressContact { get; set; }

        [JsonPropertyName("customer_occupation")]
        public CustomerOccupation? CustomerOccupation { get; set; }

        [JsonPropertyName("office_address")]
        public OfficeAddress? OfficeAddress { get; set; }

        [JsonPropertyName("customer_contact")]
        public CustomerContact? CustomerContact { get; set; }

        [JsonPropertyName("cust_created_date")]
        public string? CustCreatedDate { get; set; }
    }

    public class CustomerInfoTh
    {
        [JsonPropertyName("thai_title")]
        public string? ThaiTitle { get; set; }

        [JsonPropertyName("thai_first_name")]
        public string? ThaiFirstName { get; set; }

        [JsonPropertyName("thai_middle_name")]
        public string? ThaiMiddleName { get; set; }

        [JsonPropertyName("thai_last_name")]
        public string? ThaiLastName { get; set; }

        [JsonPropertyName("thai_full_name")]
        public string? ThaiFullName { get; set; }
    }

    public class CustomerInfoEn
    {
        [JsonPropertyName("en_title")]
        public string? EnTitle { get; set; }

        [JsonPropertyName("en_first_name")]
        public string? EnFirstName { get; set; }

        [JsonPropertyName("en_middle_name")]
        public string? EnMiddleName { get; set; }

        [JsonPropertyName("en_last_name")]
        public string? EnLastName { get; set; }

        [JsonPropertyName("en_full_name")]
        public string? EnFullName { get; set; }
    }

    public class Identifier
    {
        [JsonPropertyName("card_number")]
        public string? CardNumber { get; set; }

        [JsonPropertyName("card_type")]
        public string? CardType { get; set; }

        [JsonPropertyName("card_issuing_country")]
        public string? CardIssuingCountry { get; set; }

        [JsonPropertyName("card_issue_date")]
        public string? CardIssueDate { get; set; }

        [JsonPropertyName("card_expiry_date")]
        public string? CardExpiryDate { get; set; }
    }

    public class CustomerAddress
    {
        public string? IdCardAddressNumber { get; set; }
        [JsonPropertyName("id_card_street_address1")]
        public string? IdCardStreetAddress1 { get; set; }

        [JsonPropertyName("id_card_street_address2")]
        public string? IdCardStreetAddress2 { get; set; }

        [JsonPropertyName("id_card_address_subdistrict")]
        public string? IdCardAddressSubdistrict { get; set; }

        [JsonPropertyName("id_card_address_district")]
        public string? IdCardAddressDistrict { get; set; }

        [JsonPropertyName("id_card_address_province")]
        public string? IdCardAddressProvince { get; set; }

        [JsonPropertyName("id_card_address_zipcode")]
        public string? IdCardAddressZipcode { get; set; }

        [JsonPropertyName("id_card_address_country")]
        public string? IdCardAddressCountry { get; set; }

        [JsonPropertyName("id_card_address_full")]
        public string? IdCardAddressFull { get; set; }
    }

    public class CustomerContactAddress
    {
        public string? ContactAddressNumber { get; set; }
        [JsonPropertyName("contact_street_address1")]
        public string? ContactStreetAddress1 { get; set; }

        [JsonPropertyName("contact_street_address2")]
        public string? ContactStreetAddress2 { get; set; }

        [JsonPropertyName("contact_address_subdistrict")]
        public string? ContactAddressSubdistrict { get; set; }

        [JsonPropertyName("contact_address_district")]
        public string? ContactAddressDistrict { get; set; }

        [JsonPropertyName("contact_address_province")]
        public string? ContactAddressProvince { get; set; }

        [JsonPropertyName("contact_address_zipcode")]
        public string? ContactAddressZipcode { get; set; }

        [JsonPropertyName("contact_address_country")]
        public string? ContactAddressCountry { get; set; }

        [JsonPropertyName("contact_address_full")]
        public string? ContactAddressFull { get; set; }
    }

    public class CustomerOccupation
    {
        [JsonPropertyName("occupation_code")]
        public string? OccupationCode { get; set; }

        [JsonPropertyName("idp_specific_occupation_desc")]
        public string? IdpSpecificOccupationDesc { get; set; }

        [JsonPropertyName("office_name")]
        public string? OfficeName { get; set; }
    }

    public class OfficeAddress
    {
        public string? OfficeAddressNumber { get; set; }
        [JsonPropertyName("office_street_address1")]
        public string? OfficeStreetAddress1 { get; set; }

        [JsonPropertyName("office_street_address2")]
        public string? OfficeStreetAddress2 { get; set; }

        [JsonPropertyName("office_address_subdistrict")]
        public string? OfficeAddressSubdistrict { get; set; }

        [JsonPropertyName("office_address_district")]
        public string? OfficeAddressDistrict { get; set; }

        [JsonPropertyName("office_address_province")]
        public string? OfficeAddressProvince { get; set; }

        [JsonPropertyName("office_address_zipcode")]
        public string? OfficeAddressZipcode { get; set; }

        [JsonPropertyName("office_address_country")]
        public string? OfficeAddressCountry { get; set; }

        [JsonPropertyName("office_full_address")]
        public string? OfficeFullAddress { get; set; }
    }

    public class CustomerContact
    {
        [JsonPropertyName("home_tel_no")]
        public string? HomeTelNo { get; set; }

        [JsonPropertyName("home_tel_no_ext")]
        public string? HomeTelNoExt { get; set; }

        [JsonPropertyName("mobile_tel_no")]
        public string? MobileTelNo { get; set; }

        [JsonPropertyName("email_addr")]
        public string? EmailAddr { get; set; }

        [JsonPropertyName("nationality")]
        public string? Nationality { get; set; }

        [JsonPropertyName("non_iso_nationality_description")]
        public string? NonIsoNationalityDescription { get; set; }

        [JsonPropertyName("income")]
        public string? Income { get; set; }

        [JsonPropertyName("marital_status")]
        public string? MaritalStatus { get; set; }

        [JsonPropertyName("gender")]
        public string? Gender { get; set; }
    }
}

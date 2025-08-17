using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification.ChangeRequest;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Investors.Queries.GetMonthlyAccountOpeningReportQuery
{
    public class GetMonthlyAccountOpeningReportQuery : IRequest<List<GetMonthlyAccountOpeningReportQueryResult>>
    {
        public string FromDateTime { get; set; }
        public string ToDateTime { get; set; }
        public string InvestorId { get; set; }
        public string InvestorName { get; set; }
        public string IdOrPassportNumber { get; set; }
        public string Email { get; set; }
        public string MobilePhone { get; set; }
        public string DateOfBirth { get; set; }
        public int? Age { get; set; }
        public string CountryOfResidence { get; set; }
        public string Nationality { get; set; }
        public string Occupation { get; set; }
        public string AccountOpenedDate { get; set; }
        public int? RiskLevel { get; set; }
        public string Risk3Reason { get; set; }
    }

    internal class GetMonthlyAccountOpeningReportQueryHandler : IRequestHandler<GetMonthlyAccountOpeningReportQuery, List<GetMonthlyAccountOpeningReportQueryResult>>
    {
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IVerificationRepository<KycApplication> _kycRepository;
        private readonly IVerificationRepository<KycApplicationChangeRequest> _changeRequestRepository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public GetMonthlyAccountOpeningReportQueryHandler(
             IExchangeRepository<Investor> investorRepository,
             IVerificationRepository<KycApplication> kycRepository,
             IVerificationRepository<KycApplicationChangeRequest> changeRequestRepository,
             IDateTimeProvider dateTimeProvider)
        {
            _investorRepository = investorRepository;
            _kycRepository = kycRepository;
            _changeRequestRepository = changeRequestRepository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<List<GetMonthlyAccountOpeningReportQueryResult>> Handle(GetMonthlyAccountOpeningReportQuery request, CancellationToken cancellationToken)
        {
            var toDate = _dateTimeProvider.Parse(request.ToDateTime).AddHours(-7);
            var fromDate = _dateTimeProvider.Parse(request.FromDateTime).AddHours(-7);
            var kycs = await _kycRepository.QueryDefinitionAsync(e => e.Where(a => !a.IsRenewKyc
                                                                                   && a.ApprovedDateTime >= fromDate
                                                                                   && a.ApprovedDateTime <= toDate), cancellationToken);
            var ids = kycs.Select(e => e.Id);
            var changeRequests = (await _changeRequestRepository.QueryDefinitionAsync(e => e.Where(a => ids.Contains(a.Before.Id)), cancellationToken))
                                                                                .Select(b => b.Before.OktaId).Distinct().ToHashSet<string>();

            var oktaIds = kycs.Select(s => s.OktaId);
            var investors = (await _investorRepository.QueryDefinitionAsync(i => i.Where(c => oktaIds.Contains(c.OktaId)), cancellationToken));

            var results = new List<GetMonthlyAccountOpeningReportQueryResult>();
            var isAutoApprove = default(bool);
            var investorId = default(string);
            foreach (var kyc in kycs)
            {
                isAutoApprove = kyc.RiskLevel3?.RiskLevel != 3 && !changeRequests.Contains(kyc.OktaId);
                investorId = investors.FirstOrDefault(i => i.OktaId == kyc.OktaId).Id;

                results.Add(new GetMonthlyAccountOpeningReportQueryResult
                {
                    InvestorId = investorId,
                    FullName = string.IsNullOrEmpty(kyc.FirstNameThai)
                                    ? string.IsNullOrEmpty(kyc.MiddleNameEnglish)
                                        ? $"{kyc.Title?.English} {kyc.FirstNameEnglish} {kyc.LastNameEnglish}"
                                        : $"{kyc.Title?.English} {kyc.FirstNameEnglish} {kyc.MiddleNameEnglish} {kyc.LastNameEnglish}"
                                    : string.IsNullOrEmpty(kyc.MiddleNameThai)
                                        ? $"{kyc.Title?.Thai} {kyc.FirstNameThai} {kyc.LastNameThai}"
                                        : $"{kyc.Title?.Thai} {kyc.FirstNameThai} {kyc.MiddleNameThai} {kyc.LastNameThai}",
                    IdOrPassportNumber = !string.IsNullOrEmpty(kyc.NationalIdCard?.IdCardNumber)
                                            ? kyc.NationalIdCard?.IdCardNumber
                                            : kyc.Passport?.PassportNumber,
                    Email = kyc.EmailAddress,
                    MobilePhone = kyc.MobilePhone,
                    Age = kyc.SubmittedDateTime.HasValue ? kyc.SubmittedDateTime.Value.Year - kyc.DateOfBirth.Year : 0,
                    DateOfBirth = kyc.DateOfBirth,
                    Occupation = kyc.Occupation is null
                                ? default
                                : kyc.Occupation.Occupation?.English == "Other"
                                    ? kyc.Occupation.Occupation?.Description
                                    : kyc.Occupation.Occupation?.English,
                    BusinessType = kyc.Occupation is null
                                ? default
                                : kyc.Occupation.BusinessType?.English == "Other"
                                    ? kyc.Occupation.BusinessType?.Description
                                    : kyc.Occupation.BusinessType?.English,
                    JobTitle = kyc.Occupation is null
                                ? default
                                : kyc.Occupation.JobTitle?.English == "Other"
                                    ? kyc.Occupation.JobTitle?.Description
                                    : kyc.Occupation.JobTitle?.English,
                    MaritalStatus = kyc.Family is not null && kyc.Family.IsMarried.HasValue && kyc.Family.IsMarried.Value
                                    ? "Married"
                                    : "Single",
                    SpouseFullName = kyc.Family is null
                                    ? default
                                    : string.IsNullOrEmpty(kyc.Family.Spouse?.MiddleName)
                                        ? $"{kyc.Family.Spouse?.FirstName} {kyc.Family.Spouse?.LastName}"
                                        : $"{kyc.Family.Spouse?.FirstName} {kyc.Family.Spouse?.MiddleName} {kyc.Family.Spouse?.LastName}",
                    CountryOfResidence = kyc.Address?.Current?.Country?.CountryShortName,
                    Nationality = kyc.Nationality?.English,
                    AccountOpenedDate = kyc.ApprovedDateTime.Value,
                    AutoApprove = isAutoApprove,
                    ApprovedBy = kyc.RiskLevel3.RiskLevel != 3 && !isAutoApprove
                                ? kyc.LastUpdatedBy
                                : kyc.RiskLevel3?.RiskLevel == 3
                                    ? kyc.RiskLevel3.Approves is null
                                        ? default
                                        : string.Join(", ", kyc.RiskLevel3.Approves.Select(e => e.Name))
                                    : "System",
                    SuitabilityTestDate = kyc.SuitabilityTest.LastUpdateDateTime,
                    CompanyName = kyc.Occupation?.CompanyName,
                    CurrentAddress = GetFormattedAddress(kyc.Address.Current),
                    BusinessAddress = GetFormattedAddress(kyc.Occupation?.CompanyAddress),
                    HouseRegistrationAddress = GetFormattedAddress(kyc.Address.HouseRegisteredAddress),
                    SuitabilityTestScore = kyc.SuitabilityTest.Questions.Sum(e => e.Score),
                    RiskLevel = kyc.RiskLevel3 is null ? default : kyc.RiskLevel3.RiskLevel,
                    Risk3Reason = kyc.RiskLevel3 is null ? default : kyc.RiskLevel3?.Reasons?.Select(e => e.Message).ToList(),
                    DopaStatus = kyc.Dopa is null ? default : kyc.Dopa.Status,
                    ComplyAdvantageStatus = kyc.ComplyAdvantage is null ? default : kyc.ComplyAdvantage.Status,
                    LedStatus = kyc.Led is null ? default : kyc.Led.Status
                });
            }

            var dateOfBirth = _dateTimeProvider.Parse(request.DateOfBirth);
            var accountOpenedDate = _dateTimeProvider.Parse(request.AccountOpenedDate);
            var filteredResults = results.Where(e => (string.IsNullOrEmpty(request.InvestorId) || e.InvestorId.Contains(request.InvestorId))
                                       && (string.IsNullOrEmpty(request.InvestorName) || e.FullName.Contains(request.InvestorName))
                                       && (string.IsNullOrEmpty(request.IdOrPassportNumber) || e.IdOrPassportNumber.Contains(request.IdOrPassportNumber))
                                       && (string.IsNullOrEmpty(request.Email) || e.Email.Contains(request.Email))
                                       && (string.IsNullOrEmpty(request.MobilePhone) || e.MobilePhone.Contains(request.MobilePhone))
                                       && (dateOfBirth == default || e.DateOfBirth == dateOfBirth)
                                       && (request.Age == null || e.Age == request.Age)
                                       && (string.IsNullOrEmpty(request.CountryOfResidence) || e.CountryOfResidence.Contains(request.CountryOfResidence))
                                       && (string.IsNullOrEmpty(request.Nationality) || e.Nationality.Contains(request.Nationality))
                                       && (string.IsNullOrEmpty(request.Occupation) || e.Occupation.Contains(request.Occupation))
                                       && (accountOpenedDate == default || e.AccountOpenedDate.AddHours(7).Date == accountOpenedDate)
                                       && (request.RiskLevel == null || e.RiskLevel == request.RiskLevel)
                                       && (string.IsNullOrEmpty(request.Risk3Reason) || e.Risk3Reason.Contains(request.Risk3Reason))).ToList();
            var recordNumber = 1;
            filteredResults.ForEach(e => e.No = recordNumber++);
            return filteredResults;
        }

        private string GetFormattedAddress(AddressInformation address)
        {
            if (address is null)
                return default;

            return address.Country.IsThailand
                        ? string.Join(" ", new[]
                        {
                            address.ThailandAddress.AddressNumber,
                            address.ThailandAddress.Address1,
                            address.ThailandAddress.Address2,
                            address.ThailandAddress.SubDistrict.Thai ?? address.ThailandAddress.SubDistrict.English,
                            address.ThailandAddress.District.Thai ?? address.ThailandAddress.District.English,
                            address.ThailandAddress.Province.Thai ?? address.ThailandAddress.Province.English,
                            address.ThailandAddress.SubDistrict.PostalCode,
                            address.Country.Thai ?? address.Country.English
                        })
                        : string.Join(" ", new[]
                        {
                            address.ForeignAddress.AddressNumber,
                            address.ForeignAddress.Address1,
                            address.ForeignAddress.Address2,
                            address.ForeignAddress.City,
                            address.ForeignAddress.State,
                            address.ForeignAddress.PostalCode,
                            address.Country.English
                        });
        }
    }
}

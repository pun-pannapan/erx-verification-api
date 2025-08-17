using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Investors.Queries.GetRenewKycReportQuery
{
    public class GetRenewKycReportQuery : IRequest<List<GetRenewKycReportQueryResult>>
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }

    internal class GetRenewKycReportQueryCommand : IRequestHandler<GetRenewKycReportQuery, List<GetRenewKycReportQueryResult>>
    {
        private readonly IVerificationRepository<KycApplication> _kycRepository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public GetRenewKycReportQueryCommand(
            IVerificationRepository<KycApplication> kycRepository,
            IDateTimeProvider dateTimeProvider)
        {
            _kycRepository = kycRepository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<List<GetRenewKycReportQueryResult>> Handle(GetRenewKycReportQuery request, CancellationToken cancellationToken)
        {
            var fromDate = _dateTimeProvider.Parse(request.FromDate).AddHours(-7);
            var toDate = _dateTimeProvider.Parse(request.ToDate).AddDays(1).AddHours(-7);
            var kycs = (await _kycRepository.QueryDefinitionAsync(e => e.Where(a =>
                                a.Investor != null
                                && a.Investor.SuitabilityTest != null
                                && a.Investor.SuitabilityTest.NextTestDate != null), cancellationToken))
                                .Where(k => k.Investor.SuitabilityTest.NextTestDate.Value >= fromDate
                                        && k.Investor.SuitabilityTest.NextTestDate!.Value < toDate);
           
            var currentDate = _dateTimeProvider.UtcNow.Date;
            var results = new List<GetRenewKycReportQueryResult>();
            var order = 1;
            foreach (var k in kycs)
            {
                var isLockedAccount = k.SubmittedDateTime.HasValue
                                        ? false
                                        : currentDate >= k.Investor.SuitabilityTest?.NextTestDate.Value.UtcDateTime.Date;
                results.Add(new GetRenewKycReportQueryResult
                {
                    Order = order++,
                    InvestorId = k.Investor.Id,
                    FullNameTh = k.Investor.ThailandIdCard?.Front?.NameTh,
                    FullNameEn = k.Investor.FullName,
                    Nationality = k.Nationality?.English,
                    CustomerType = k.InvestorType,
                    Email = k.EmailAddress,
                    RiskLevel = k.RiskLevel3?.RiskLevel,
                    SubmittedDate = k.SubmittedDateTime.HasValue
                                        ? DateTime.SpecifyKind(k.SubmittedDateTime.Value, DateTimeKind.Utc)
                                        : null,
                    NextTestDate = k.Investor.SuitabilityTest?.NextTestDate.Value.UtcDateTime,
                    AccountOpenedDate = k.ApprovedDateTime,
                    IsLockedAccount = isLockedAccount,
                    LockAccountDate = isLockedAccount 
                                        ? k.Investor.SuitabilityTest?.NextTestDate.Value.UtcDateTime
                                        : null
                });
            }

            return results;
        }
    }
}

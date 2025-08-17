using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using ERX;
using ERX.Axis.Data;
using MediatR;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Queries.GetRiskUpdatedApplicationsQuery
{
    public class GetRiskUpdatedApplicationsQuery : AzureAdHttpContextRequest, IRequest<GetRiskUpdatedApplicationsQueryResult>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public string InvestorId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerType { get; set; }
        public string EmailAddress { get; set; }
        public string ComplyAdvantageStatus { get; set; }
        public int? PreviousRiskLevel { get; set; }
        public int? CurrentRiskLevel { get; set; }
        public string SubmittedDateTime { get; set; }
        public string LastUpdateBy { get; set; }
        public string SortColumn { get; set; } = "lastUpdateDateTime";
        public string SortBy { get; set; } = "ASC";
    }

    internal class GetRiskUpdatedApplicationsQueryHandler : IRequestHandler<GetRiskUpdatedApplicationsQuery, GetRiskUpdatedApplicationsQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public GetRiskUpdatedApplicationsQueryHandler(IVerificationRepository<KycApplication> repository, IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<GetRiskUpdatedApplicationsQueryResult> Handle(GetRiskUpdatedApplicationsQuery request, CancellationToken cancellationToken)
        {
            var query = await _repository.QueryDefinitionAsync(e => e.Where(
                f => f.IsRenewKyc &&
                     f.ComplyAdvantage != null &&
                     f.MatiVerification != null &&
                     f.Dopa != null &&
                     f.Led != null &&
                     f.Investor != null &&
                     (f.RiskUpdateApprove == null || f.RiskUpdateApprove.Status != IdentityStatus.Completed)), cancellationToken);

            query = query.Where(e => e.ComplyAdvantage.Status == IdentityStatus.Completed &&

                                     e.MatiVerification.Status == IdentityStatus.Completed &&

                                     (e.Dopa.Status == IdentityStatus.Completed ||
                                      e.Dopa.Status == IdentityStatus.NotRequired) &&

                                     (e.Led.Status == IdentityStatus.Completed ||
                                      e.Led.Status == IdentityStatus.NotRequired) &&

                                     (e.AccreditedInvestorStatus == IdentityStatus.Completed ||
                                      e.AccreditedInvestorStatus == IdentityStatus.NotRequired));

            query = SearchFilterKycOps(request, query, cancellationToken);

            query = SortKycOps(request, query, cancellationToken);

            var count = query.Count();
            request.Page = request.Page < 1 ? 1 : request.Page;
            request.PageSize = request.PageSize < 1 ? 1 : request.PageSize;
            var skip = (request.Page - 1) * request.PageSize;
            var results = query
                .Skip(skip)
                .Take(request.PageSize)
                .ToList()
                .Select(e => new RiskUpdatedApplication
                {
                    ApplicationId = e.Id,
                    OktaId = e.OktaId,
                    InvestorId = Uuid.Parse(Guid.Parse(e.InvestorId)),
                    EmailAddress = e.EmailAddress,
                    CustomerCode = e.InvestorId,
                    CustomerName = $"{e.FirstNameEnglish} {e.MiddleNameEnglish} {e.LastNameEnglish}".Replace("  ", " "),
                    FirstNameEnglish = e.FirstNameEnglish,
                    MiddleNameEnglish = e.MiddleNameEnglish,
                    LastNameEnglish = e.LastNameEnglish,
                    FirstNameThai = e.FirstNameThai,
                    MiddleNameThai = e.MiddleNameThai,
                    LastNameThai = e.LastNameThai,
                    RegisteredDateTime = e.CreatedDateTime,
                    LastUpdateDateTime = e.LastUpdateDateTime,
                    SubmittedDateTime = e.SubmittedDateTime,
                    RejectReason = e.RejectReason,
                    CurrentRiskLevel = e.RiskLevel3?.RiskLevel ?? 0,
                    PreviousRiskLevel = e.Investor.IsRiskLevel3 ? 3 : 2,
                    CustomerType = string.IsNullOrWhiteSpace(e.InvestorType)
                        ? e.Investor?.InvestorType?.ToString()
                        : e.InvestorType,
                    LastUpdatedBy = e.LastUpdatedBy
                });

            return new GetRiskUpdatedApplicationsQueryResult
            {
                Total = count,
                Page = request.Page,
                PageSize = request.PageSize,
                Pages = (count + request.PageSize) / request.PageSize,
                HasMore = count > (skip + request.PageSize),
                Applications = results.ToList()
            };
        }

        private IQueryable<KycApplication> SearchFilterKycOps(GetRiskUpdatedApplicationsQuery request, IQueryable<KycApplication> query, CancellationToken cancellationToken)
        {
            #region Filter Sprint OCT-W3-18-2022 => [RedescignKYC] Unable to filter on OC>Application> KYC
            #region Filter InvestorId
            {
                if (!string.IsNullOrWhiteSpace(request.InvestorId))
                {
                    query = query.Where(x => Uuid.Parse(Guid.Parse(x.InvestorId)).ToString().Contains(request.InvestorId));
                }
            }
            #endregion
            #region Filter CustomerName
            {
                if (!string.IsNullOrWhiteSpace(request.CustomerName))
                {
                    query = query.Where(x => string.Concat(x.FirstNameEnglish, " ", x.MiddleNameEnglish, " ", x.LastNameEnglish).Trim().ToLower().Contains(request.CustomerName.ToLower()));
                }
            }
            #endregion
            #region Filter CustomerType
            {
                if (!string.IsNullOrWhiteSpace(request.CustomerType))
                {
                    var customerType = Enum.Parse<CustomerType>(request.CustomerType);
                    query = query.Where(x => x.Investor.InvestorType != null && x.Investor.InvestorType == customerType);
                }
            }
            #endregion   
            #region Filter EmailAddress
            {
                if (!string.IsNullOrWhiteSpace(request.EmailAddress))
                {
                    query = query.Where(x => x.EmailAddress.ToLower().Contains(request.EmailAddress.ToLower()));
                }
            }
            #endregion
            #region Filter LastUpdateBy
            {
                if (!string.IsNullOrWhiteSpace(request.LastUpdateBy))
                {
                    query = query.Where(x => x.LastUpdatedBy != null && x.LastUpdatedBy.ToLower().Contains(request.LastUpdateBy.ToLower()));
                }
            }
            #endregion
            #region Filter SubmittedDateTime
            {
                if (!string.IsNullOrWhiteSpace(request.SubmittedDateTime))
                {
                    var parseDate = _dateTimeProvider.Parse(request.SubmittedDateTime);
                    query = query.Where(x => x.SubmittedDateTime.HasValue && x.SubmittedDateTime.Value.Date == parseDate.Date);
                }
            }
            #endregion
            #region Filter CurrentRiskLevel
            {
                if (request.CurrentRiskLevel is not null)
                {
                    query = query.Where(x => x.RiskLevel3 != null && x.RiskLevel3.RiskLevel == request.CurrentRiskLevel);
                }
            }
            #endregion
            #region Filter PreviousRiskLevel
            {
                if (request.PreviousRiskLevel is not null)
                {
                    var previousRiskLevelCompare = request.PreviousRiskLevel == 3;
                    query = query.Where(x => x.Investor.IsRiskLevel3 == previousRiskLevelCompare);
                }
            }
            #endregion
            #endregion
            return query;
        }

        private IQueryable<KycApplication> SortKycOps(GetRiskUpdatedApplicationsQuery request, IQueryable<KycApplication> query, CancellationToken cancellationToken)
        {
            #region [OC-Account opening>KYC] Add sorting column functionality

            Expression<Func<KycApplication, object>> expression = request.SortColumn switch
            {
                "investorId" => x => Uuid.Parse(Guid.Parse(x.InvestorId)).ToString(),
                "customerName" => x => string.Concat(x.FirstNameEnglish, " ", x.MiddleNameEnglish, " ", x.LastNameEnglish).Trim().ToLower(),
                "customerType" => x => x.Investor == null ? string.Empty : x.Investor.InvestorType.ToString(),
                "emailAddress" => x => x.EmailAddress.ToLower(),
                "currentRiskLevel" => x => x.RiskLevel3 != null ? x.RiskLevel3.RiskLevel : null,
                "previousRiskLevel" => x => x.Investor.IsRiskLevel3 ? 3 : 2,
                "submittedDateTime" => x => x.SubmittedDateTime,
                "lastUpdatedBy" => x => x.LastUpdatedBy,
                _ => x => x.LastUpdateDateTime,
            };

            var orderBy = string.IsNullOrWhiteSpace(request.SortBy) ? SortColumnBy.DESC : Enum.Parse<SortColumnBy>(request.SortBy, true);

            query = orderBy == SortColumnBy.DESC ? query.OrderByDescending(expression) : query.OrderBy(expression);

            #endregion

            return query;
        }
    }
}

using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using ERX;
using MediatR;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Queries.GetReKycApplicationsQuery
{
    public class GetReKycApplicationsQuery : AzureAdHttpContextRequest, IRequest<GetReKycApplicationsQueryResult>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public string InvestorId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerType { get; set; }
        public string EmailAddress { get; set; }
        public string ComplyAdvantageStatus { get; set; }
        public string DopaStatus { get; set; }
        public string LedStatus { get; set; }
        public string MatiStatus { get; set; }
        public string State { get; set; }
        public bool? IsFatcaCompleted { get; set; }
        public string SubmittedDateTime { get; set; }
        public string LastUpdateBy { get; set; }
        public string SortColumn { get; set; } = "lastUpdateDateTime";
        public bool? CompleteState { get; set; }
        public string SortBy { get; set; } = "ASC";
    }

    internal class GetReKycApplicationsQueryHandler : IRequestHandler<GetReKycApplicationsQuery, GetReKycApplicationsQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public GetReKycApplicationsQueryHandler(IVerificationRepository<KycApplication> repository, IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<GetReKycApplicationsQueryResult> Handle(GetReKycApplicationsQuery request, CancellationToken cancellationToken)
        {
            var query = await _repository.QueryDefinitionAsync(e => e.Where(
                f => request.CompleteState == null || request.CompleteState.Value == false ?
                    (
                     f.IsRenewKyc &&
                     f.SubmittedDateTime != null &&
                     f.State != KycState.Completed &&
                     f.Investor != null
                    ) :
                    (
                     f.IsRenewKyc &&
                     f.State != KycState.Completed
                    )), cancellationToken);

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
                .Select(e => new ReApplication
                {
                    ApplicationId = e.Id,
                    OktaId = e.OktaId,
                    InvestorId = Uuid.Parse(Guid.Parse(e.InvestorId)),
                    State = e.State,
                    CustomerType = e.Investor.InvestorType?.ToString(),
                    EmailAddress = e.EmailAddress,
                    CustomerCode = e.InvestorId,
                    CustomerName = string.Concat(e.FirstNameEnglish, " ", e.MiddleNameEnglish, " ", e.LastNameEnglish).Trim(),
                    FirstNameEnglish = e.FirstNameEnglish,
                    MiddleNameEnglish = e.MiddleNameEnglish,
                    LastNameEnglish = e.LastNameEnglish,
                    FirstNameThai = e.FirstNameThai,
                    MiddleNameThai = e.MiddleNameThai,
                    LastNameThai = e.LastNameThai,
                    RegisteredDateTime = e.CreatedDateTime,
                    LastUpdateDateTime = e.LastUpdateDateTime,
                    ComplyAdvantage = e.ComplyAdvantage,
                    Led = e.Led,
                    Dopa = e.Dopa,
                    Mati = e.MatiVerification,
                    RiskLevel3 = e.RiskLevel3,
                    SubmittedDateTime = e.SubmittedDateTime,
                    AccreditedInvestorType = e.AccreditedInvestorType,
                    AccreditedInvestorStatus = e.AccreditedInvestorStatus,
                    IsThaiNationality = e.Nationality?.IsThai,
                    //IsFatcaCompleted = e.Fatca?.IsVerified ?? false,
                    IsFatcaCompleted = null,
                    IsXdInvestor = e.IsXdInvestor,
                    RejectReason = e.RejectReason,
                    LastUpdatedBy = e.LastUpdatedBy,
                    IsHr02 = e.Hr02,
                    IsHr08 = e.Hr08,
                    IsSpouseHr02 = e.SpouseHr02,
                    IsSpouseHr08 = e.SpouseHr08
                });

            return new GetReKycApplicationsQueryResult
            {
                Total = count,
                Page = request.Page,
                PageSize = request.PageSize,
                Pages = (count + request.PageSize) / request.PageSize,
                HasMore = count > (skip + request.PageSize),
                Applications = results.ToList()
            };
        }

        private IQueryable<KycApplication> SearchFilterKycOps(GetReKycApplicationsQuery request, IQueryable<KycApplication> query, CancellationToken cancellationToken)
        {
            #region Filter Sprint DEC-W3-23-2022 => [RedescignKYC] Unable to filter on OC>Application> KYC > All Pending Tab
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
                    query = query.Where(x => x.Investor.InvestorType != null && Enum.GetName(x.Investor.InvestorType.Value).ToLowerInvariant().Contains(request.CustomerType.ToLowerInvariant()));
                }
            }
            #endregion   
            #region Filter EmailAddress
            {
                if (!string.IsNullOrWhiteSpace(request.EmailAddress))
                {
                    query = query.Where(x => x.EmailAddress.ToLowerInvariant().Contains(request.EmailAddress.ToLowerInvariant()));
                }
            }
            #endregion
            #region Filter State
            {
                if (!string.IsNullOrWhiteSpace(request.State))
                {
                    query = query.Where(x => Enum.GetName(x.State).ToLowerInvariant().Contains(request.State.ToLowerInvariant()));
                }
            }
            #endregion
            #region Filter IsFatcaCompleted
            {
                if (request.IsFatcaCompleted != null)
                {
                    query = query.Where(x => x.Fatca.IsVerified == request.IsFatcaCompleted);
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
            #region Filter ComplyAdvantageVerification
            {
                if (!string.IsNullOrWhiteSpace(request.ComplyAdvantageStatus))
                {
                    var complyAdvantageVerification = Enum.Parse<IdentityStatus>(request.ComplyAdvantageStatus);
                    query = query.Where(x => x.ComplyAdvantage != null && x.ComplyAdvantage.Status == complyAdvantageVerification);
                }
            }
            #endregion
            #region Filter LedVerification
            {
                if (!string.IsNullOrWhiteSpace(request.LedStatus))
                {
                    var ledVerification = Enum.Parse<IdentityStatus>(request.LedStatus);
                    query = query.Where(x => x.Led != null && x.Led.Status == ledVerification);
                }
            }
            #endregion
            #region Filter DopaVerification
            {
                if (!string.IsNullOrWhiteSpace(request.DopaStatus))
                {
                    var dopaVerification = Enum.Parse<IdentityStatus>(request.DopaStatus);
                    query = query.Where(x => x.Dopa != null && x.Dopa.Status == dopaVerification);
                }
            }
            #endregion
            #region Filter MatiVerification
            {
                if (!string.IsNullOrWhiteSpace(request.MatiStatus))
                {
                    var matiVerification = Enum.Parse<IdentityStatus>(request.MatiStatus);
                    query = query.Where(x => x.MatiVerification != null && x.MatiVerification.Status == matiVerification);
                }
            }
            #endregion
            #endregion
            return query;
        }

        private IQueryable<KycApplication> SortKycOps(GetReKycApplicationsQuery request, IQueryable<KycApplication> query, CancellationToken cancellationToken)
        {
            #region Sort Sprint Sprint DEC-W3-23-2022 => [RedescignKYC] Unable to filter on OC>Application> KYC > All Pending Tab

            if (request.SortColumn == "riskLevel")
            {
                var orderBy = string.IsNullOrWhiteSpace(request.SortBy) ? SortColumnBy.DESC : Enum.Parse<SortColumnBy>(request.SortBy, true);
                query = orderBy == SortColumnBy.DESC ? query.OrderByDescending(x => x.RiskLevel3 == null ? 0 : x.RiskLevel3.RiskLevel)
                    : query.OrderBy(x => x.RiskLevel3 == null ? 0 : x.RiskLevel3.RiskLevel);
            }
            else
            {
                Expression<Func<KycApplication, object>> expression = request.SortColumn switch
                {
                    "investorId" => x => Uuid.Parse(Guid.Parse(x.InvestorId)).ToString(),
                    "customerName" => x => string.Concat(x.FirstNameEnglish, " ", x.MiddleNameEnglish, " ", x.LastNameEnglish).Trim().ToLower(),
                    "customerType" => x => x.Investor == null ? string.Empty : x.Investor.InvestorType.Value.ToString(),
                    "emailAddress" => x => x.EmailAddress.ToLower(),
                    "registeredDateTime" => x => x.CreatedDateTime,
                    "kycState" => x => Enum.GetName(x.State),
                    "state" => x => Enum.GetName(x.State),
                    "riskLevel" => x => x.RiskLevel3 != null ? 0 : x.RiskLevel3.RiskLevel,
                    "submittedDateTime" => x => x.SubmittedDateTime,
                    "lastUpdatedBy" => x => x.LastUpdatedBy,
                    _ => x => x.LastUpdateDateTime,
                };

                var orderBy = string.IsNullOrWhiteSpace(request.SortBy) ? SortColumnBy.DESC : Enum.Parse<SortColumnBy>(request.SortBy, true);

                query = orderBy == SortColumnBy.DESC ? query.OrderByDescending(expression) : query.OrderBy(expression);
            }

            #endregion

            return query;
        }
    }
}

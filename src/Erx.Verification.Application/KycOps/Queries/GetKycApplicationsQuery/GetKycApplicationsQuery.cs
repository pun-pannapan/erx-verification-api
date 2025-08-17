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

namespace Erx.Verification.Application.KycOps.Queries.GetKycApplicationsQuery
{
    public class GetKycApplicationsQuery : AzureAdHttpContextRequest, IRequest<GetKycApplicationsQueryResult>
    {
        public int? Page { get; set; }
        public int? PageSize { get; set; }
        public bool IsRiskLevel3 { get; set; }
        public bool IsRejected { get; set; }
        public string ApplicationId { get; set; }
        public string OktaId { get; set; }
        public string KycState { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string FirstNameEnglish { get; set; }
        public string FirstNameThai { get; set; }
        public string MiddleNameEnglish { get; set; }
        public string MiddleNameThai { get; set; }
        public string LastNameEnglish { get; set; }
        public string LastNameThai { get; set; }
        public string CustomerType { get; set; }
        public string EmailAddress { get; set; }
        public bool? IsXdInvestor { get; set; }
        public bool? IsFatcaCompleted { get; set; }
        public bool IsPendingApprove { get; set; }
        public bool IsPendingApplication { get; set; }
        public string AccreditedInvestorType { get; set; }
        public string AccreditedInvestorStatus { get; set; }
        public string RejectReason { get; set; }
        public string RegisteredDateTime { get; set; }
        public string LastUpdateDateTime { get; set; }
        public string SubmittedDateTime { get; set; }
        public string ComplyAdvantageVerification { get; set; }
        public string LedVerification { get; set; }
        public string DopaVerification { get; set; }
        public string MatiVerification { get; set; }
        public string NfcVerification { get; set; }
        public string RiskLevel3 { get; set; }
        public int? RiskLevel { get; set; }
        public int? NdidStatus { get; set; }
        public string SortColumn { get; set; } = "registeredDateTime";
        public string SortBy { get; set; } = "DESC";
        public bool? testField { get; set; }
    }

    internal class GetKycApplicationsQueryHandler : IRequestHandler<GetKycApplicationsQuery, GetKycApplicationsQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public GetKycApplicationsQueryHandler(IVerificationRepository<KycApplication> repository, IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<GetKycApplicationsQueryResult> Handle(GetKycApplicationsQuery request, CancellationToken cancellationToken)
        {
            var query = await _repository.QueryDefinitionAsync(e => e.Where(f =>
                !f.IsRenewKyc &&
                f.State != KycState.Completed &&
                (!f.IsInvestorUpdated ||

                 //(f.Fatca == null || !f.Fatca.IsVerified) ||

                 (f.Dopa.Status != IdentityStatus.Completed &&
                  f.Dopa.Status != IdentityStatus.NotRequired) ||

                 (f.Led.Status != IdentityStatus.Completed &&
                  f.Led.Status != IdentityStatus.NotRequired) ||

                 (f.AccreditedInvestorStatus != IdentityStatus.Completed &&
                  f.AccreditedInvestorStatus != IdentityStatus.NotRequired) ||

                  (f.ComplyAdvantage.Status != IdentityStatus.Completed) ||

                 (f.MatiVerification.Status != IdentityStatus.Completed))), cancellationToken);

            query = request.IsRejected
                ? query.Where(e => e.State == KycState.Rejected)
                : query.Where(e => e.State != KycState.Rejected);

            if (request.IsRiskLevel3)
            {
                query = query.Where(e => e.RiskLevel3 != null &&
                                         e.RiskLevel3.RiskLevel == 3);
                //e.RiskLevel3.Status != IdentityStatus.Completed);
            }
            if (request.IsPendingApplication)
            {
                query = query.Where(e => e.SubmittedDateTime == null);
            }

            if (request.IsPendingApprove)
            {
                query = query.Where(e => e.SubmittedDateTime != null);
            }
            if (request.testField is not null && request.testField == true)
            {
                query = query.Where(e => e.KnowledgeTest != null && e.KnowledgeTest.Status == KnowledgeTestStatus.Completed);
            }
            if (request.testField is not null && request.testField == false)
            {
                query = query.Where(e => e.KnowledgeTest == null || e.KnowledgeTest.Status == KnowledgeTestStatus.Unfinished);
            }

            query = SearchFilterKycOps(request, query, cancellationToken);
            query = SortKycOps(request, query, cancellationToken);

            var count = query.Count();
            var page = request.Page is null ? 1 : request.Page < 1 ? 1 : request.Page ?? 1;
            var pageSize = request.PageSize < 1 ? 1 : request.PageSize ?? 1;
            var skip = request.Page is null ? 0 : (request.Page - 1) * request.PageSize ?? 0;

            if (request.Page is not null && request.PageSize is not null)
            {
                query = query.Skip(skip).Take(pageSize);
            }

            var results = query.ToList()
            .Select(e => new Application
            {
                ApplicationId = e.Id,
                OktaId = e.OktaId,
                InvestorId = Uuid.Parse(Guid.Parse(e.InvestorId)),
                State = e.State,
                EmailAddress = e.EmailAddress,
                CustomerCode = e.InvestorId,
                CustomerName = string.Concat(e.FirstNameEnglish, " ", e.MiddleNameEnglish, " ", e.LastNameEnglish).Trim(),
                TitleNameEnglish = e.Title?.English,
                TitleNameThai = e.Title?.Thai,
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
                //IsFatcaCompleted = e.Fatca?.IsVerified ?? false,
                IsFatcaCompleted = null,
                IsThaiNationality = e.Nationality?.IsThai,
                IsXdInvestor = e.IsXdInvestor,
                RejectReason = e.RejectReason,
                CustomerType = e.InvestorType,
                RiskLevel = e.RiskLevel3?.RiskLevel,
                IdentityThirdParty = e.IdentityThirdParty,
                KnowledgeTest = e.KnowledgeTest,
                NewForeignerRegister = e.NewForeignerRegister
            });

            return new GetKycApplicationsQueryResult
            {
                Total = count,
                Page = page,
                PageSize = pageSize,
                Pages = (count + pageSize) / pageSize,
                HasMore = count > (skip + pageSize),
                Applications = results.ToList()
            };
        }

        private IQueryable<KycApplication> SearchFilterKycOps(GetKycApplicationsQuery request, IQueryable<KycApplication> query, CancellationToken cancellationToken)
        {
            #region Filter Sprint SEP-W1-2-2022 => [RedescignKYC] Unable to filter on OC>Application> KYC
            #region Filter ApplicationId
            {
                if (!string.IsNullOrWhiteSpace(request.ApplicationId))
                {
                    query = query.Where(x => x.Id.Contains(request.ApplicationId));
                }
            }
            #endregion
            #region Filter OktaId
            {
                if (!string.IsNullOrWhiteSpace(request.OktaId))
                {
                    query = query.Where(x => x.OktaId.Contains(request.OktaId));
                }
            }
            #endregion
            #region Filter KycState
            {
                if (!string.IsNullOrWhiteSpace(request.KycState))
                {
                    var kycStateEnum = Enum.Parse<KycState>(request.KycState);
                    query = query.Where(x => x.State == kycStateEnum);
                }
            }
            #endregion
            #region Filter CustomerCode
            {
                if (!string.IsNullOrWhiteSpace(request.CustomerCode))
                {
                    query = query.Where(x => x.InvestorId.ToLower().Contains(request.CustomerCode.ToLower()));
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
            #region Filter FirstNameEnglish
            {
                if (!string.IsNullOrWhiteSpace(request.FirstNameEnglish))
                {
                    query = query.Where(x => x.FirstNameEnglish.Contains(request.FirstNameEnglish));
                }
            }
            #endregion
            #region Filter FirstNameThai
            {
                if (!string.IsNullOrWhiteSpace(request.FirstNameThai))
                {
                    query = query.Where(x => x.FirstNameThai.Contains(request.FirstNameThai));
                }
            }
            #endregion
            #region Filter MiddleNameEnglish
            {
                if (!string.IsNullOrWhiteSpace(request.MiddleNameEnglish))
                {
                    query = query.Where(x => x.MiddleNameEnglish.Contains(request.MiddleNameEnglish));
                }
            }
            #endregion
            #region Filter MiddleNameThai
            {
                if (!string.IsNullOrWhiteSpace(request.MiddleNameThai))
                {
                    query = query.Where(x => x.MiddleNameThai.Contains(request.MiddleNameThai));
                }
            }
            #endregion
            #region Filter LastNameEnglish
            {
                if (!string.IsNullOrWhiteSpace(request.LastNameEnglish))
                {
                    query = query.Where(x => x.LastNameEnglish.Contains(request.LastNameEnglish));
                }
            }
            #endregion
            #region Filter LastNameThai
            {
                if (!string.IsNullOrWhiteSpace(request.LastNameThai))
                {
                    query = query.Where(x => x.LastNameThai.Contains(request.LastNameThai));
                }
            }
            #endregion
            #region Filter CustomerType
            {
                if (!string.IsNullOrWhiteSpace(request.CustomerType))
                {
                    query = query.Where(x => x.InvestorType != null && x.InvestorType.ToLower().Contains(request.CustomerType.ToLower()));
                }
            }
            #endregion
            #region Filter EmailAddress
            {
                if (!string.IsNullOrWhiteSpace(request.EmailAddress))
                {
                    query = query.Where(x => x.EmailAddress != null && x.EmailAddress.ToLower().Contains(request.EmailAddress.ToLower()));
                }
            }
            #endregion
            #region Filter IsXdInvestor
            {
                if (request.IsXdInvestor != null)
                {
                    query = query.Where(x => x.IsXdInvestor == request.IsXdInvestor);
                }
            }
            #endregion
            #region Filter IsFatcaCompleted
            {
                if (request.IsFatcaCompleted != null)
                {
                    query = query.Where(x => x.Fatca != null && x.Fatca.IsVerified == request.IsFatcaCompleted);
                }
            }
            #endregion
            #region Filter AccreditedInvestorType
            {
                if (!string.IsNullOrWhiteSpace(request.AccreditedInvestorType))
                {
                    query = query.Where(x => x.AccreditedInvestorType.Contains(request.AccreditedInvestorType));
                }
            }
            #endregion
            #region Filter AccreditedInvestorStatus
            {
                if (!string.IsNullOrWhiteSpace(request.AccreditedInvestorStatus))
                {
                    var accreditedInvestorStatusEnum = Enum.Parse<IdentityStatus>(request.AccreditedInvestorStatus);
                    query = query.Where(x => x.AccreditedInvestorStatus == accreditedInvestorStatusEnum);
                }
            }
            #endregion
            #region Filter RejectReason
            {
                if (!string.IsNullOrWhiteSpace(request.RejectReason))
                {
                    query = query.Where(x => x.RejectReason.Contains(request.RejectReason));
                }
            }
            #endregion
            #region Filter RegisteredDateTime
            {
                if (!string.IsNullOrWhiteSpace(request.RegisteredDateTime))
                {
                    var parseDate = _dateTimeProvider.Parse(request.RegisteredDateTime);
                    query = query.Where(x => x.CreatedDateTime.Date == parseDate.Date);
                }
            }
            #endregion
            #region Filter LastUpdateDateTime
            {
                if (!string.IsNullOrWhiteSpace(request.LastUpdateDateTime))
                {
                    var parseDate = _dateTimeProvider.Parse(request.LastUpdateDateTime);
                    query = query.Where(x => x.LastUpdateDateTime.Date == parseDate.Date);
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
                if (!string.IsNullOrWhiteSpace(request.ComplyAdvantageVerification))
                {
                    var complyAdvantageVerification = Enum.Parse<IdentityStatus>(request.ComplyAdvantageVerification);
                    query = query.Where(x => x.ComplyAdvantage != null && x.ComplyAdvantage.Status == complyAdvantageVerification);
                }
            }
            #endregion
            #region Filter LedVerification
            {
                if (!string.IsNullOrWhiteSpace(request.LedVerification))
                {
                    var ledVerification = Enum.Parse<IdentityStatus>(request.LedVerification);
                    query = query.Where(x => x.Led != null && x.Led.Status == ledVerification);
                }
            }
            #endregion
            #region Filter NfcVerification
            {
                if (!string.IsNullOrWhiteSpace(request.NfcVerification))
                {
                    var nfcVerification = Enum.Parse<ForeignerDocumentVerificationStatus>(request.NfcVerification);
                    query = query.Where(x => x.NewForeignerRegister != null && x.NewForeignerRegister.DocumentVerificationStatus == nfcVerification);
                }
            }
            #endregion
            #region Filter DopaVerification
            {
                if (!string.IsNullOrWhiteSpace(request.DopaVerification))
                {
                    var dopaVerification = Enum.Parse<IdentityStatus>(request.DopaVerification);
                    query = query.Where(x => x.Dopa != null && x.Dopa.Status == dopaVerification);
                }
            }
            #endregion
            #region Filter MatiVerification
            {
                if (!string.IsNullOrWhiteSpace(request.MatiVerification))
                {
                    var matiVerification = Enum.Parse<IdentityStatus>(request.MatiVerification);
                    query = query.Where(x => x.MatiVerification != null && x.MatiVerification.Status == matiVerification);
                }
            }
            #endregion
            #region Filter RiskLevel3
            {
                if (!string.IsNullOrWhiteSpace(request.RiskLevel3))
                {
                    var riskLevel3 = Enum.Parse<IdentityStatus>(request.RiskLevel3);
                    query = query.Where(x => x.RiskLevel3 != null && x.RiskLevel3.Status == riskLevel3);
                }
            }
            #endregion
            #region Filter RiskLevel
            {
                if (request.RiskLevel != null)
                {
                    query = query.Where(x => x.RiskLevel3 != null && x.RiskLevel3.RiskLevel == request.RiskLevel);
                }
            }
            #endregion
            #region Filter IsXdInvestor
            {
                if (request.IsXdInvestor != null)
                {
                    query = query.Where(x => x.IsXdInvestor == request.IsXdInvestor);
                }
            }
            #endregion
            #endregion

            #region Filter Ndid Spring JUL-W1-2024 => [NDID] Add NDID KYC
            #region Filter Ndid Status
            {
                if (request.NdidStatus != null)
                {
                    if (request.NdidStatus == 400)
                    {
                        query = query.Where(e => e.IdentityThirdParty != null && e.IdentityThirdParty.Ndid != null && (e.IdentityThirdParty.Ndid.Status == 400 || e.IdentityThirdParty.Ndid.Status == 500));
                    }
                    else if (request.NdidStatus == 1)
                    {
                        query = query.Where(e => e.IdentityThirdParty == null || e.IdentityThirdParty.Ndid == null || e.IdentityThirdParty.Ndid.Status == 1);
                    }
                    else
                    {
                        query = query.Where(e => e.IdentityThirdParty != null && e.IdentityThirdParty.Ndid != null && e.IdentityThirdParty.Ndid.Status == request.NdidStatus);
                    }
                }
            }
            #endregion
            #endregion
            return query;
        }

        private IQueryable<KycApplication> SortKycOps(GetKycApplicationsQuery request, IQueryable<KycApplication> query, CancellationToken cancellationToken)
        {
            #region [OC-Account opening>KYC] Add sorting column functionality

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
                    "customerName" => x => string.Concat(x.FirstNameEnglish, " ", x.MiddleNameEnglish, " ", x.LastNameEnglish).Trim().ToLower(),
                    "customerType" => x => x.InvestorType,
                    "emailAddress" => x => x.EmailAddress.ToLower(),
                    "kycState" => x => Enum.GetName(x.State),
                    "riskLevel" => x => x.RiskLevel3 != null ? 0 : x.RiskLevel3.RiskLevel,
                    "submittedDateTime" => x => x.SubmittedDateTime,
                    "registeredDateTime" => x => x.CreatedDateTime,
                    "lastActivity" => x => x.LastUpdateDateTime,
                    "isXdInvestor" => x => x.IsXdInvestor,
                    "state" => x => Enum.GetName(x.State),
                    "rejectReason" => x => x.RejectReason,
                    _ => x => x.CreatedDateTime,
                };

                var orderBy = string.IsNullOrWhiteSpace(request.SortBy) ? SortColumnBy.DESC : Enum.Parse<SortColumnBy>(request.SortBy, true);

                query = orderBy == SortColumnBy.DESC ? query.OrderByDescending(expression) : query.OrderBy(expression);
            }

            #endregion

            return query;
        }
    }
}

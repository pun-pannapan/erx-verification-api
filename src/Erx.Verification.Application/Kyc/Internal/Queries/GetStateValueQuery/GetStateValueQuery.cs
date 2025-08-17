using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetStateValueQuery
{
    public class GetStateValueQuery : KycApplicationRequest, IRequest<object>
    {
        public string State { get; set; }
    }

    internal class GetStateValueQueryHandler : IRequestHandler<GetStateValueQuery, object>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IMediator _mediator;

        public GetStateValueQueryHandler(IVerificationRepository<KycApplication> repository, IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        public async Task<object> Handle(GetStateValueQuery request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId);
            var state = Enum.Parse<KycState>(request.State, true);
            object proxyRequest = state switch
            {
                KycState.TermsAndConditions => new GetTermsAndConditionsQuery.GetTermsAndConditionsQuery { ApplicationId = application.Id },
                KycState.Nationality => new GetNationalityQuery.GetNationalityQuery { ApplicationId = application.Id },
                KycState.Passport => new GetPassportQuery.GetPassportQuery { ApplicationId = application.Id },
                KycState.NfcPassport => new GetNfcPassprotQuery.GetNfcPassportQuery { ApplicationId = application.Id },
                KycState.NationalIdCardFront => new GetNationalIdCardFrontQuery.GetNationalIdCardFrontQuery { ApplicationId = application.Id },
                KycState.NationalIdCardBack => new GetNationalIdCardBackQuery.GetNationalIdCardBackQuery { ApplicationId = application.Id },
                KycState.Address => new GetAddressQuery.GetAddressQuery { ApplicationId = application.Id },
                KycState.Occupation => new GetOccupationQuery.GetOccupationQuery { ApplicationId = application.Id },
                KycState.FamilyInformation => new GetFamilyInformationQuery.GetFamilyInformationQuery { ApplicationId = application.Id },
                KycState.LivenessTest => new GetLivenessTestQuery.GetLivenessTestQuery { ApplicationId = application.Id },
                KycState.NdidTerms => new GetNdidTermsQuery.GetNdidTermsQuery { ApplicationId = application.Id },
                KycState.UpgradeNdidTerms => new GetNdidTermsQuery.GetNdidTermsQuery { ApplicationId = application.Id },
                KycState.NdidSelectIdps => new GetNdidIdpsQuery.GetNdidIdpsQuery { ApplicationId = application.Id },
                KycState.UpgradeNdidSelectIdps => new GetNdidIdpsQuery.GetNdidIdpsQuery { ApplicationId = application.Id },
                //For Mockup purpose
                KycState.NdidSelectIdpsMock => new GetNdidIdpsMockUpQuery.GetNdidIdpsMockUpQuery { ApplicationId = application.Id },
                KycState.NdidProcess => new GetNdidProcessQuery.GetNdidProcessQuery { ApplicationId = application.Id },
                KycState.UpgradeNdidProcess => new GetNdidProcessQuery.GetNdidProcessQuery { ApplicationId = application.Id },
                KycState.Fatca => new GetFatcaQuery.GetFatcaQuery { ApplicationId = application.Id },
                KycState.FatcaTerms => new GetFatcaTermsQuery.GetFatcaTermsQuery { ApplicationId = application.Id },
                KycState.SuitTest1 => new GetSuitabilityTestQuery.GetSuitabilityTestQuery { ApplicationId = application.Id, Number = 1 },
                KycState.SuitTest2 => new GetSuitabilityTestQuery.GetSuitabilityTestQuery { ApplicationId = application.Id, Number = 2 },
                KycState.SuitTest3 => new GetSuitabilityTestQuery.GetSuitabilityTestQuery { ApplicationId = application.Id, Number = 3 },
                KycState.SuitTest4 => new GetSuitabilityTestQuery.GetSuitabilityTestQuery { ApplicationId = application.Id, Number = 4 },
                KycState.SuitTest5 => new GetSuitabilityTestQuery.GetSuitabilityTestQuery { ApplicationId = application.Id, Number = 5 },
                KycState.SuitTest6 => new GetSuitabilityTestQuery.GetSuitabilityTestQuery { ApplicationId = application.Id, Number = 6 },
                KycState.SuitTest7 => new GetSuitabilityTestQuery.GetSuitabilityTestQuery { ApplicationId = application.Id, Number = 7 },
                KycState.SuitTest8 => new GetSuitabilityTestQuery.GetSuitabilityTestQuery { ApplicationId = application.Id, Number = 8 },
                KycState.SuitTest9 => new GetSuitabilityTestQuery.GetSuitabilityTestQuery { ApplicationId = application.Id, Number = 9 },
                KycState.SuitTest10 => new GetSuitabilityTestQuery.GetSuitabilityTestQuery { ApplicationId = application.Id, Number = 10 },
                KycState.SuitTest11 => new GetSuitabilityTestQuery.GetSuitabilityTestQuery { ApplicationId = application.Id, Number = 11 },
                KycState.SuitTest12 => new GetSuitabilityTestQuery.GetSuitabilityTestQuery { ApplicationId = application.Id, Number = 12 },
                KycState.SuitTestScore => new GetSuitabilityTestScoreQuery.GetSuitabilityTestScoreQuery { ApplicationId = application.Id },
                KycState.KnowledgeTest => new GetKnowledgeTestQuery.GetKnowledgeTestQuery { ApplicationId = application.Id },
                KycState.SuitTestTermsAndConditions => new GetSuitabilityTestTermsAndConditionsQuery.GetSuitabilityTestTermsAndConditionsQuery { ApplicationId = application.Id },
                KycState.Summary => new GetSummaryQuery.GetSummaryQuery { ApplicationId = application.Id },
                _ => null
            };

            return proxyRequest is null ? null : await _mediator.Send(proxyRequest, cancellationToken);
        }
    }
}

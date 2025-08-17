using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using MediatR;
using Serilog;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetKnowledgeTestQuery
{
    public class GetKnowledgeTestQuery : KycApplicationRequest, IRequest<GetKnowledgeTestQueryResult>
    {
    }

    internal class GetKnowledgeTestQueryHandler : IRequestHandler<GetKnowledgeTestQuery, GetKnowledgeTestQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _masterDataRepository;
        private readonly IMasterDataRepository<SubDistrictMasterData> _subDistrictRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly ILogger _logger;

        public GetKnowledgeTestQueryHandler(
            IVerificationRepository<KycApplication> repository,
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository,
            IMasterDataRepository<SubDistrictMasterData> subDistrictRepository,
            IDateTimeProvider dateTimeProvider,
            ILogger logger)
        {
            _repository = repository;
            _masterDataRepository = masterDataRepository;
            _subDistrictRepository = subDistrictRepository;
            _dateTimeProvider = dateTimeProvider;
            _logger = logger;
        }

        public async Task<GetKnowledgeTestQueryResult> Handle(GetKnowledgeTestQuery request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId);
            if (application.KnowledgeTest == null)
            {
                return new GetKnowledgeTestQueryResult()
                {
                    Status = null,
                    LastUpdateDateTime = null,
                    QuestionFormId = null,
                    PassedQuestions = null,
                    IsKnowledgeTestCompleted = null
                };
            }
            return new GetKnowledgeTestQueryResult
            {
                Status = application.KnowledgeTest.Status,
                LastUpdateDateTime = application.KnowledgeTest.LastUpdateDateTime,
                QuestionFormId = application.KnowledgeTest.QuestionFormId,
                PassedQuestions = application.KnowledgeTest.PassedQuestions,
                IsKnowledgeTestCompleted = application.KnowledgeTest.IsKnowledgeTestCompleted
            };
        }
    }
}

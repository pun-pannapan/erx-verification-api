using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetSuitabilityTestScoreQuery
{
    public class GetSuitabilityTestScoreQuery : KycApplicationRequest, IRequest<GetSuitabilityTestScoreQueryResult>
    {
    }

    internal class GetSuitabilityTestScoreQueryHandler : IRequestHandler<GetSuitabilityTestScoreQuery, GetSuitabilityTestScoreQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public GetSuitabilityTestScoreQueryHandler(IVerificationRepository<KycApplication> repository, IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<GetSuitabilityTestScoreQueryResult> Handle(GetSuitabilityTestScoreQuery request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId);
            if (application.SuitabilityTest?.Questions is null || !application.SuitabilityTest.Questions.Any()) return new GetSuitabilityTestScoreQueryResult();

            var score = application.SuitabilityTest.Questions.Sum(e => e.Score);
            return new GetSuitabilityTestScoreQueryResult
            {
                Age = _dateTimeProvider.UtcNow.Year - application.DateOfBirth.Year,
                Score = score
            };
        }
    }
}

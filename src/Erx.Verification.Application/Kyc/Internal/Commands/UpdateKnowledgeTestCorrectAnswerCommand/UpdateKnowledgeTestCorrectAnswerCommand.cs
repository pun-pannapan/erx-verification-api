using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification;
using Erx.Verification.Domain.Models.Verification.KnowledgeTest;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateKnowledgeTestCorrectAnswerCommand
{
    public class UpdateKnowledgeTestCorrectAnswerCommand : UpdateKycApplicationRequest, IRequest<UpdateKnowledgeTestCorrectAnswerCommandResult>
    {
        public int QuestionFormId { get; set; }
        public int PassedQuestion { get; set; }
    }

    internal class UpdateKnowledgeTestCorrectAnswerCommandHandler : IRequestHandler<UpdateKnowledgeTestCorrectAnswerCommand, UpdateKnowledgeTestCorrectAnswerCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IVerificationRepository<KnowledgeTestQuestion> _knowledgeRepository;
        private readonly IExchangeRepository<InvestorV2> _investorV2Repository;
        private readonly IExchangeRepository<VerificationModel> _investorVerificationRepository;
        private readonly IMediator _mediator;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UpdateKnowledgeTestCorrectAnswerCommandHandler(
            IVerificationRepository<KycApplication> repository,
            IVerificationRepository<KnowledgeTestQuestion> knowledgeRepository,
            IExchangeRepository<InvestorV2> investorV2Repository,
            IExchangeRepository<VerificationModel> investorVerificationRepository,
            IMediator mediator,
            IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _knowledgeRepository = knowledgeRepository;
            _investorV2Repository = investorV2Repository;
            _investorVerificationRepository = investorVerificationRepository;
            _mediator = mediator;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<UpdateKnowledgeTestCorrectAnswerCommandResult> Handle(UpdateKnowledgeTestCorrectAnswerCommand request, CancellationToken cancellationToken)
        {
            var questions = (await _knowledgeRepository.QueryAsync(c => c.QuestionFormId == request.QuestionFormId)).FirstOrDefault();
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
            var investorV2 = (await _investorV2Repository.QueryDefinitionAsync(i => i.Where(c => c.OktaId == application.OktaId))).FirstOrDefault();

            if (questions == null)
            {
                //while investor at the halfway of Knowledge test, if the questionFormID upgrade, reset the knowledge test information
                if (application.KnowledgeTest != null)
                {
                    application.KnowledgeTest.Status = KnowledgeTestStatus.Unfinished;
                    application.KnowledgeTest.QuestionFormId = null;
                    application.KnowledgeTest.PassedQuestions = null;
                    application.KnowledgeTest.IsKnowledgeTestCompleted = false;
                    application.KnowledgeTest.LastUpdateDateTime = _dateTimeProvider.UtcNow;
                    await _mediator.Send(new UpdateKycApplicationCommand.UpdateKycApplicationCommand
                    {
                        Application = application,
                        NextState = request.NextState
                    }, cancellationToken);
                    await UpdateKnowledgeTestInvestorV2(investorV2, application.KnowledgeTest);
                }
                return new UpdateKnowledgeTestCorrectAnswerCommandResult()
                {
                    IsFormIDExist = false,
                    Message = "Question form ID has been changed"
                };
            }

            var passedQuestions = application.KnowledgeTest?.PassedQuestions ?? new List<int>();
            var questionIndex = passedQuestions.IndexOf(request.PassedQuestion);
            if (questionIndex >= 0)
            {
                passedQuestions.RemoveRange(questionIndex, passedQuestions.Count() - questionIndex);
            }
            passedQuestions.Add(request.PassedQuestion);
            var isKnowledgeTestCompleted = passedQuestions.Count() == questions.Questions.Count();
            application.KnowledgeTest = new KnowledgeTest()
            {
                Status = isKnowledgeTestCompleted ? KnowledgeTestStatus.Completed : KnowledgeTestStatus.Unfinished,
                QuestionFormId = request.QuestionFormId,
                PassedQuestions = passedQuestions,
                IsKnowledgeTestCompleted = isKnowledgeTestCompleted,
                LastUpdateDateTime = _dateTimeProvider.UtcNow
            };

            await _mediator.Send(new UpdateKycApplicationCommand.UpdateKycApplicationCommand
            {
                Application = application,
                NextState = request.NextState
            }, cancellationToken);

            /*
             * Update investor-verification model's status to pending if knowledge test is complete
             */
            if (isKnowledgeTestCompleted)
            {
                if (investorV2 != null)
                {
                    var verificationModel = (await _investorVerificationRepository.QueryAsync(v => v.InvestorId == investorV2.Id)).OrderByDescending(v => v.LastUpdateDateTime).FirstOrDefault();
                    if (verificationModel != null)
                    {
                        verificationModel.Status = VerificationStatus.Pending;
                        await _investorVerificationRepository.UpdateEntityAsync(verificationModel);
                    }
                }
            }

            await UpdateKnowledgeTestInvestorV2(investorV2, application.KnowledgeTest);

            return new UpdateKnowledgeTestCorrectAnswerCommandResult()
            {
                IsFormIDExist = true,
            };
        }

        private async Task UpdateKnowledgeTestInvestorV2(InvestorV2 investorV2, KnowledgeTest knowledgeTest)
        {
            if (investorV2 != null)
            {
                investorV2.KnowledgeTest = knowledgeTest;
                await _investorV2Repository.UpdateEntityAsync(investorV2);
            }
        }
    }
}

using Erx.Verification.Domain.Enums;
using System;
using System.Collections.Generic;
namespace Erx.Verification.Application.Kyc.Internal.Queries.GetKnowledgeTestQuery
{
    public class GetKnowledgeTestQueryResult
    {
        public KnowledgeTestStatus? Status { get; set; }
        public DateTime? LastUpdateDateTime { get; set; }
        public int? QuestionFormId { get; set; }
        public List<int> PassedQuestions { get; set; }
        public bool? IsKnowledgeTestCompleted { get; set; }
    }
}

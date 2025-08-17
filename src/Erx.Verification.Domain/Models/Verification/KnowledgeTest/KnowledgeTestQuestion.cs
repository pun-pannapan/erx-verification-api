using Erx.Verification.Domain.Attributes;
using System.Collections.Generic;

namespace Erx.Verification.Domain.Models.Verification.KnowledgeTest
{
    [ContainerName("knowledge-test")]
    public class KnowledgeTestQuestion : IBaseModel
    {
        public string Id { get; set; }
        public int QuestionFormId { get; set; }
        public List<KnowledgeTestQuestionDetail> Questions { get; set; }
    }

    public class KnowledgeTestQuestionDetail
    {
        public int Id { get; set; }
        public int CorrectAnswerId { get; set; }
        public KnowledgeTestQuestionEnContent En { get; set; }
        public KnowledgeTestQuestionThContent Th { get; set; }
    }

    public class KnowledgeTestQuestionEnContent
    {
        public string Question { get; set; }
        public string Hint { get; set; }
        public List<KnowledgeTestQuestionAnswer> Answers { get; set; }
    }

    public class KnowledgeTestQuestionThContent
    {
        public string Question { get; set; }
        public string Hint { get; set; }
        public List<KnowledgeTestQuestionAnswer> Answers { get; set; }
    }
    public class KnowledgeTestQuestionAnswer
    {
        public int Id { get; set; }
        public string Value { get; set; }
    }
}

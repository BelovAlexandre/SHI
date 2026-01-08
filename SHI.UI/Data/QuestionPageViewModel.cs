using SHI.UI.Services.Base;

namespace SHI.UI.Data
{
    public class QuestionPageViewModel
    {
        public string? AssesementName { get; set; }
        public string? EditionName { get; set; }
        public string? Created { get; set; }
        public string? LastActive { get; set; }
        public Int16 Progress { get; set; }
        public string? ProgressFraction { get; set; }
        public string? Module { get; set; }
        public int QuestionID { get; set; }
        public string? Question { get; set; }
        public string? Description { get; set; }

        private string? _questionDescription;
        public string? QuestionDescription { get; set; }

        public string? QuestionDispOrder { get; set; }
        public string? Explanation { get; set; }
        public int? PreviousQuestionId { get; set; }
        public int? NextQuestionId { get; set; }
        public bool? IsCurrentEdition { get; set; } = false;
        public Int16? EditionID { get; set; }
        public string? QuestionHealthTopics { get; set; }
        public List<VMimage> vMimages { get; set; } = new List<VMimage>();
        public List<QuestionPageResponse>? QuestionPageResponses { get; set; }
    }
}

using SHI.UI.Services.Base;

namespace SHI.UI.Data
{
    /// <summary>
    /// Temporary ViewModel to prove using new editor
    /// will be gorw to get all
    /// </summary>
    public class EditQuestionViewModel
    {
        public string QuestionTytle { get; set; } = string.Empty;   //question1
        public string QuestionText { get; set; } = string.Empty; // description
        public string QuestionExplanation { get; set; } = string.Empty;
        public string AdditionalInformation { get; set; } = string.Empty;
        public ICollection<QuestionResponse>? questionResponses { get; set; }
    }
}

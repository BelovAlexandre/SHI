using System.Linq.Expressions;

namespace SHI.UI.Data
{
    public class ModuleViewData
    {
        public byte ModuleId { get; set; }
        public int TeamIndexID { get; set; }
        public string DispModule { get; set; } = null!;
        public string? HealthTopics { get; set; }
        private string? _moduleStatus;
        public string? ModuleStatus {
            get => _moduleStatus;
            set
            {
                _moduleStatus = value;
                ModuleWrapperStyle = "col-3 text-end font-weight-bold ";
                switch (_moduleStatus.Trim())
                {
                    case "Not Started":
                        ModuleWrapperStyle += "text-brown-p";
                        DiscussionQuestionLink = "Modules/Questions/" + TeamIndexID + "/" + ModuleId + "/" + FirstQuestionId;
                        ButtonText = "Begin Module";
                        ButtonNavigateURL = "Modules/Questions/" + TeamIndexID + "/" + ModuleId + "/" + FirstQuestionId;
                        ScorecardLink = "/Modules/Scorecard/" + TeamIndexID + "/" + ModuleId;
                        break;
                    case "In Progress":
                        ModuleWrapperStyle += "text-amber-b";
                        ModuleStatusStyle = "fa-solid fa-clock";
                        DiscussionQuestionLink = "Modules/Questions/" + TeamIndexID + "/" + ModuleId + "/" + AnsweredQuestionId;
                        ButtonText = "Continue";
                        ButtonNavigateURL =   "Modules/Questions/" + TeamIndexID + "/" + ModuleId + "/" + AnsweredQuestionId;
                        ScorecardLink = "/Modules/Scorecard/" + TeamIndexID + "/" + ModuleId;
                        break;
                    case "Completed":
                        ModuleWrapperStyle += "text-green-p";
                        ModuleStatusStyle = "fa-solid fa-circle-check";
                        DiscussionQuestionLink = "Modules/Questions/" + TeamIndexID + "/" + ModuleId + "/" + FirstQuestionId;
                        ButtonText = "Review";
                        ButtonNavigateURL = "/Modules/Scorecard/" + TeamIndexID + "/" + ModuleId;
                        ScorecardLink = "/Modules/Scorecard/" + TeamIndexID + "/" + ModuleId;
                        IsNoQuestionOrCompleted = false;
                        break;
                    case "Has no Questions":
                        ModuleWrapperStyle += "text-brown-p";
                        ModuleStatusStyle = "";
                        DiscussionQuestionLink = "";
                        IsNoQuestionOrCompleted = true;
                        break;
                    default:
                        ModuleStatusStyle = "";
                        IsNoQuestionOrCompleted = false;
                        break;
                }
            }
        }
       
        public bool IsNoQuestionOrCompleted { get; set; }
        public string? DiscussionQuestionLink { get; set; }
        public string? ScorecardLink { get; set; }
        public string? ModuleStatusStyle { get; set; }
        public string? ModuleWrapperStyle { get; set; }
        private string? _discussionQuestionStatus;
        public string? DiscussionQuestionStatus 
        { 
            get => _discussionQuestionStatus; 
            set => _discussionQuestionStatus = value ==null ? "N/A" : value; 
        }
        private string? _scoreCardQuestionsStatus;
        public string? ScoreCardQuestionsStatus { 
            get => _scoreCardQuestionsStatus; 
            set => _scoreCardQuestionsStatus = value == null ? "N/A" : value; 
        }
        public int? FirstQuestionId { get; set; }
        public int? AnsweredQuestionId { get; set; }
        public string ButtonText { get; set; } = null!;
        public string ButtonNavigateURL { get; set; } = null!;
        public List<VMimage> vMimages { get; set; } = new List<VMimage>();
    }
    
}

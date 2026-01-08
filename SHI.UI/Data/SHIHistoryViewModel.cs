using System.ComponentModel.DataAnnotations;

namespace SHI.UI.Data
{
    public class SHIHistoryViewModel
    {
        [Key]
        public int TeamIndexId { get; set; }
        public DateTime CreatedDt { get; set; }
        public string IndexName { get; set; }
        public string SchoolGrade { get; set; }
        public string Title { get; set; }
        public string HealthTopics { get; set; }
        public string? HealthTopicsImages { get; set; }
        public string? ViewLink { get; set; }
        public string? ContinueLink { get; set; } = null!;
        //public string? BeginLink { get; set; } = null!;
        public string? EditLink { get; set; } = null!;
        public bool ShowCloneButton { get; set; }
        public int LastAnsweredQuestionId { get; set; }
        public int LastAnsweredModuleId { get; set; }
        public bool Archive { get; set; }
        public string? CompleteDate { get; set; }
        public bool Completed { get; set; } = false;
        public bool? IsCurrentEdition { get; set; } = false;
        public List<VMimage> vMimages { get; set; } = new List<VMimage>();
    }

    public class VMimage
    {
        public string? ImagePatch { get; set; }
        public string? ImageTitle { get; set; }
    }
}

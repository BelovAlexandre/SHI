using SHI.UI.Services.Base;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace SHI.UI.Data
{
    public class SHICreateViewModel
    {
        public int TeamId { get; set; }
        [Required]
        [StringLength(100, MinimumLength = 4)]
        [Display(Name = "SHI Name")]
        [RegularExpression(@"^[a-zA-Z0-9_ -]*$", ErrorMessage = "Invalid SHI Name")]
        public string SHIName { get; set; } = null!;   // IndexName
        [Required]
        public int SchoolGradeId { get; set; }    // schoolLevel
        public List<HealthTopicViewModel>? HealthTopics { get; set; }
        public List<LkuSchoolGradeRead>? lkuSchoolGradeReads { get; set; }

        private Regex regex = new Regex(@"^[a-zA-Z0-9_ -]*$");
        private bool _isSaveDisabled;
        public bool IsSaveDisabled
        {
            get
            {
                // Check if SHIName is valid
                if (string.IsNullOrEmpty(SHIName) ||
                    SHIName.Length < 4 ||
                    SHIName.Length > 100 ||
                    !Regex.IsMatch(SHIName, @"^[a-zA-Z0-9_ -]*$"))
                {
                    return true;
                }

                // check if healtopics are selected
                if (HealthTopics != null && HealthTopics.Any())
                {
                    if (HealthTopics.Where(x => x.IsCheceked == true).Any())
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
                else
                {
                    return true;
                }
            }
            set
            {
                _isSaveDisabled = value;
            }
        }
        // Additioanl Properies for clone
        public bool IsClone { get; set; } = false;
        public int SelectedShiID { get; set; }
    }

}

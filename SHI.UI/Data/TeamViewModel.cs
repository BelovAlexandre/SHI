using Microsoft.AspNetCore.Mvc.Rendering;
using SHI.UI.Attributes;
using SHI.UI.Shared;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace SHI.UI.Data
{
    /// <summary>
    /// https://www.nuget.org/packages/LinkDotNet.ValidationExtensions
    /// </summary>
    public class TeamViewModel : INotifyPropertyChanged
    {
        private bool doSubmit;
        private bool addEmail;
        private bool removeEmail;

        [Required]
        [StringLength(100, MinimumLength = 4)]
        [Display(Name = "Team Name")]
        [RegularExpression(@"^[a-zA-Z0-9_ -]*$", ErrorMessage = "Invalid Team Name")]
        public string TeamName { get; set; } = null!;
        public bool ValidateSchoolId { get => AssessmentTypeId == 1; }
        public bool ValidateDistrictId { get => AssessmentTypeId != 3; }
        public bool ValidateStateCode { get => ValidateDistrictId; }

        private string? _stateCode;

        [RequiredIfAttribute("ValidateStateCode", true, ErrorMessage = "State is required")]
        [Display(Name = "State")]
        public string? StateCode
        {
            get => _stateCode;
            set => _stateCode = value == "0" ? null : value;
        }

        [Required]
        public int AssessmentTypeId
        {
            get => _assessmentTypeId;
            set
            {
                _assessmentTypeId = value;
                if (_assessmentTypeId == 1)
                {

                }
                if (_assessmentTypeId == 3)
                {
                    StateCode = "0";
                    DistrictId = string.Empty;
                    SchoolId = string.Empty;

                }
                if (_assessmentTypeId == 2)
                {
                    SchoolId = string.Empty;
                }
                OnPropertyChanged(nameof(AssessmentTypeId));
            }


        }

        private int _assessmentTypeId;

        [RequiredIfAttribute("ValidateDistrictId", true, ErrorMessage = "District ID is required")]
        [StringLength(50)]
        [Display(Name = "District ID")]
        public string? DistrictId { get; set; }


        [RequiredIfAttribute("ValidateSchoolId", true, ErrorMessage = "School ID is required")]
        [StringLength(50)]
        [Display(Name = "School ID")]
        public string? SchoolId { get; set; }

        // View part:
        [StringLength(255)]
        [Display(Name = "Team Member Email Addresses")]
        //[EmailAddress(ErrorMessage = "Email is not valid.")]
        [RegularExpression(@"^[A-Za-z0-9](([_\.\-]?[a-zA-Z0-9]+)*)@([A-Za-z0-9]+)(([\.\-]?[a-zA-Z0-9]+)*)\.([A-Za-z]{2,})$", ErrorMessage = "Please enter a valid Email")]
        [ConditionalEmailValidation(ErrorMessage = "Please enter a valid Email")]
        public string? TeamMemberEmail { get; set; }
        public List<SelectListItem>? Emails { get; set; }
        // To disable

        public bool hasEmails { get; set; }

        // For the buttons:
        public bool DoSubmit
        {
            get { return doSubmit; }
            set
            {
                doSubmit = value;
                if (doSubmit == true)
                {
                    AddEmail = false;
                    RemoveEmail = false;
                }
            }
        }
        public bool AddEmail
        {
            get { return addEmail; }
            set
            {
                addEmail = value;
                if (addEmail == true)
                {
                    DoSubmit = false;
                    RemoveEmail = false;
                }
            }
        }
        public bool RemoveEmail
        {
            get { return removeEmail; }
            set
            {
                removeEmail = value;
                if (removeEmail == true)
                {
                    DoSubmit = false;
                    AddEmail = false;
                }

            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}

using System.ComponentModel.DataAnnotations;

namespace SHI.UI.Data
{
    public class ForgotRefNumberViewModel
    {
        [Key]
        public int TeamId { get; set; }
        [StringLength(255)]
        [Display(Name = "Team Member Email Addresses")]
        //[EmailAddress(ErrorMessage = "Email is not valid.")]
        [RegularExpression(@"^[A-Za-z0-9](([_\.\-]?[a-zA-Z0-9]+)*)@([A-Za-z0-9]+)(([\.\-]?[a-zA-Z0-9]+)*)\.([A-Za-z]{2,})$", ErrorMessage = "Please enter a valid Email")]
        public string? TeamMemberEmail { get; set; }
        public bool DoSubmit { get; set; }
        public bool NotFound { get; set; }
        public bool HasSent { get; set; }
    }
}

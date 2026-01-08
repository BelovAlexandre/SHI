using SHI.UI.Services.Base;
using System.ComponentModel.DataAnnotations;

namespace SHI.UI.Data
{
    public class ContactUsModel
    {
        [Required]
        [StringLength(255)]
        public string? Name { get; set; }

        [Required]
        public List<LkuSubject>? Subjects { get; set; }

        [Required]
        public string? SubjectName { get; set; }

        [Required]
        [Display(Name = "Subject")] // Fixed typo: was "Sunbject"
        public List<LkuOrganization>? Organizations { get; set; }

        [Required]
        [Display(Name = "Organization")]
        public string? OrganizationTypeName { get; set; }

        [Required]
        [StringLength(255)]
        [Display(Name = "Email Address")]
        //[EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Please enter a valid email address.")]
        public string? EmailAddress { get; set; }

        [Required]
        [StringLength(5000)]
        public string? Comments { get; set; }

        [Phone]
        [RegularExpression(@"^(?:\+?[0-9 ]{1,15})?$", ErrorMessage = "The Phone Number field is not a valid phone number")]
        [Required(AllowEmptyStrings = true)]
        public string? Telephone { get; set; }

        public string? ReferNumber { get; set; }
    }
}
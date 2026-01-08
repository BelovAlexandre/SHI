using System.ComponentModel.DataAnnotations;
namespace SHI.UI.Data
{
    public class LoginModel
    {
        [Required]
        [StringLength(20)]
        [Display(Name = "Reference Number")]
        public string? ReferenceNumber { get; set; }
    }
}

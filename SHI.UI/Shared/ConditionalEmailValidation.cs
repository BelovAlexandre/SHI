using SHI.UI.Data;
using System.ComponentModel.DataAnnotations;

namespace SHI.UI.Shared
{
    public class ConditionalEmailValidation : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var model = (TeamViewModel)validationContext.ObjectInstance;
            if (model.hasEmails)
            {
                return ValidationResult.Success;
            }
            else
            {
                return new ValidationResult("At least one Email is required");
            }
        }
    }
}

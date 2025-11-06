using System.ComponentModel.DataAnnotations;

namespace EmployeeVerification.Models
{
    public class ValidationSA:ValidationAttribute
    {
      
        [Required(ErrorMessage = "Please enter a valid South African ID number.")]
        [Display(Name = "RSA ID Number")]
        [StringLength(13, MinimumLength = 13, ErrorMessage = "SA ID number must be 13 digits")]
        public string IdNumber { get; set; }

        [Required]
        [Display(Name = "SARS TAX Number")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "SARS tax number must be 10 digits")]
        public string sarsNumber { get; set; }

        [Required]
        [Display(Name = "UIF Number ")]
        [StringLength(9, MinimumLength = 9, ErrorMessage = "UIF number must be 10 OR 9 digits")]
        public string uifNumber { get; set; }
    }
}

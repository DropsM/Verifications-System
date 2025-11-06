using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;
using Google.Cloud.Firestore;
using EmployeeVerification.Interfaces;

namespace EmployeeVerification.Models
{

    [FirestoreData]
    public class Employee
    {
    
        public string Department { get; set; }
        public string VerificationStatus { get; set; }
        public string Contact { get; set; }
        public string RsaId { get; set; }
        public string Location { get; set; }
        public int UploadedDocs { get; set; }

        [Display(Name = "ID Number")]
        [Required(ErrorMessage = "ID Number is required.")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "The Student Number may " +
            "only be 10 digits")]
        [RegularExpression("^[0-9]+$", ErrorMessage = "Only digits are allowed")]
 
        [FirestoreProperty] public string? IdNumber { get; set; }


        [FirestoreProperty] public int? EmployeeNo { get; set; }
        [FirestoreProperty] public int? EmployeeId { get; set; }

        [FirestoreProperty] public string Status { get; set; } = "Pending";

        [Display(Name = "First Name")]
        [Required(ErrorMessage = "First Name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "The First Name may not be" +
            " shorter 2 characters or more than 50 characters")]
        [RegularExpression("^[a-zA-Z]+$", ErrorMessage = "Only characters are allowed")]
        [FirestoreProperty]
        public string? FirstName { get; set; }

        [Display(Name = "Surname")]
        [Required(ErrorMessage = "Surname is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "The Surname may not be" +
            " shorter 2 characters or more than 50 characters")]
        [RegularExpression("^[a-zA-Z]+$", ErrorMessage = "Only characters are allowed")]
        [FirestoreProperty]
        public string? Surname { get; set; }

        // Fixed FullName property to use a getter instead of a field initializer  
        public string FullName => $"{FirstName} {Surname}";

        [Display(Name = "Enrollment Date")]
        [Required(ErrorMessage = "Enrollment Date is required")]
        [DisplayFormat(DataFormatString = "{0:yyyy/MM/dd}")]
        [DataType(DataType.Date)]
        [FirestoreProperty]
        public DateTime EnrollmentDate { get; set; }

        [Display(Name = "Position")]
        [Required(ErrorMessage = "Position is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "The Position may not be" +
            " shorter 2 characters or more than 50 characters")]
        [RegularExpression("^[a-zA-Z]+$", ErrorMessage = "Only characters are allowed")]
        [FirestoreProperty]
        public string Position { get; set; }

        [Display(Name = "Photo Identicate")]
        [FirestoreProperty]
        public string? Photo { get; set; }

        [Display(Name = "Contact Mail")]
        [Required(ErrorMessage = "Contact Mail")]
        [FirestoreProperty]
        public string? Email { get; set; }
    }
}

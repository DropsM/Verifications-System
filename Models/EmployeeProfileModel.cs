using System.Collections.Generic;

namespace EmployeeVerification.Models
{
    public class EmployeeProfileModel
    {
        public string FullName { get; set; }
        public string Department { get; set; }
        public string EmployeeId { get; set; }
        public string Email { get; set; }
        public string Contact { get; set; }
        public string RsaId { get; set; }
        public string Location { get; set; }

        public string Position { get; set; }
        public DateTime HireDate { get; set; }
        public string EmploymentStatus { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public List<EmploymentHistoryModel> EmploymentHistory { get; set; } = new();
    }

    public class EmploymentHistoryModel
    {
        public string Title { get; set; }
        public string Duration { get; set; }
        public string Department { get; set; }
    }
}

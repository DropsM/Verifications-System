namespace EmployeeVerification.Models
{
    public class DashboardViewModel
    {
        public int TotalEmployees { get; set; }
        public int VerifiedEmployees { get; set; }
        public int RejectedEmployees { get; set; }
        public double ApprovalRate { get; set; }
    }
}

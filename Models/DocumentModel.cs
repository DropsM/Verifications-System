namespace EmployeeVerification.Models
{
    //GITSOURCE CODE
    public enum DocumentStatus
    {
        Pending,
        Uploaded,
        Rejected
    }
    public class DocumentModel
    {
        public string Title { get; set; } = string.Empty;
        public DocumentStatus Status { get; set; } = DocumentStatus.Pending;
        public string? Filename { get; set; }
    }
}

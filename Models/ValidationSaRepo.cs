namespace EmployeeVerification.Models
{
    public  class ValidationSaRepo
    {
        //Local storage for id,uif and sars number
        private static List<ValidationSA> validationSAs = new List<ValidationSA>();

        public  IEnumerable<ValidationSA> GetValidationSAs() => validationSAs;

        public  void AddValidationSA(ValidationSA validationSA)
        {
            validationSAs.Add(validationSA);
        }
    }
}

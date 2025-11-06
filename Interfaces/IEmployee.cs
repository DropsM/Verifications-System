using EmployeeVerification.Models;

namespace EmployeeVerification.Interfaces
{
    public interface IEmployee
    {
        IQueryable<Employee> GetEmployee(string searchString, string sortOrder);
        Employee Details(string id);
        Employee ByEmail(string id);
        Employee Create(Employee employee);
        Employee Edit(Employee employee);
        bool Delete(Employee employee);
        bool IsExist(string id);
    }
}

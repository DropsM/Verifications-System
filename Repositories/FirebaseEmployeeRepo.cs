using EmployeeVerification.Interfaces;
using EmployeeVerification.Models;
using Google.Cloud.Firestore;

namespace EmployeeVerification.Repositories
{
    public class FirebaseEmployeeRepo : IEmployee
    {
        private readonly CollectionReference _col;
  
        public FirebaseEmployeeRepo(FirestoreDb db)
        {
            _col = db.Collection("Employees"); // collection name
        }

        public Employee Create(Employee employee)
        {
            _col.Document(employee.IdNumber).SetAsync(employee).GetAwaiter().GetResult();
            return employee;
        }

        public bool Delete(Employee employee)
        {
            _col.Document(employee.IdNumber).DeleteAsync().GetAwaiter().GetResult();
            // Return false if it no longer exists:
            var snap = _col.Document(employee.IdNumber).GetSnapshotAsync().GetAwaiter().GetResult();
            return snap.Exists; // adjust to your original IsExist logic
        }

        public Employee Details(string id)
        {
            var snap = _col.Document(id).GetSnapshotAsync().GetAwaiter().GetResult();
            return snap.Exists ? snap.ConvertTo<Employee>() : null;
        }

        public Employee ByEmail(string email)
        {
            var query = _col.WhereEqualTo("Email", email).Limit(1);
            var docs = query.GetSnapshotAsync().GetAwaiter().GetResult();
            return docs.Count > 0 ? docs[0].ConvertTo<Employee>() : null;
        }

        public Employee Edit(Employee employee)
        {
            _col.Document(employee.IdNumber).SetAsync(employee, SetOptions.Overwrite)
                .GetAwaiter().GetResult();
            return employee;
        }

        // Keep your signature but return IQueryable for paging/sorting downstream
        public IQueryable<Employee> GetEmployee(string searchString, string sortOrder)
        {
            // Pull all (you can refine with Firestore queries too)
            var all = _col.GetSnapshotAsync().GetAwaiter().GetResult()
                          .Select(d => d.ConvertTo<Employee>());

            if (!string.IsNullOrWhiteSpace(searchString))
                all = all.Where(s => s.IdNumber?.Contains(searchString, StringComparison.OrdinalIgnoreCase) == true);

            all = sortOrder switch
            {
                "number_desc" => all.OrderByDescending(s => s.IdNumber),
                "name_desc" => all.OrderByDescending(s => s.Surname),
                "Date" => all.OrderBy(s => s.EnrollmentDate),
                "date_desc" => all.OrderByDescending(s => s.EnrollmentDate),
                _ => all.OrderBy(s => s.IdNumber),
            };

            return all.AsQueryable();
        }

        public bool IsExist(string id)
        {
            var snap = _col.Document(id).GetSnapshotAsync().GetAwaiter().GetResult();
            return snap.Exists;
        }
        //Sample Code for Integrating Downloadable PDF for reports

        //public async Task AddAsync(Student student)
        //{
        //    // Convert all DateTime fields to UTC
        //    student.DateOfBirth = student.DateOfBirth.ToUniversalTime();
        //    student.EnrollmentDate = student.EnrollmentDate.ToUniversalTime(); // if you have this

        //    await _col.AddAsync(student);
        //}

    }
}

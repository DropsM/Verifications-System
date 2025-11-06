using EmployeeVerification.Interfaces;
using EmployeeVerification.Models;
using Google.Cloud.Firestore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeVerification.Controllers
{
    //[TypeFilter(typeof(CustomExceptionFilter))]

    [Authorize(Roles = "Employee")]
    public class EmployeeController : Controller
    {
        private readonly ValidationSaRepo _repo = new ValidationSaRepo();
        public IActionResult TrackVerification()
        {
            var model = new EmployeeVerificationStatusModel();
            return View(model);
        }

        public IActionResult Profile()
        {
            var employee = new Employee
            {

                FirstName = "Sicelo Mathonsi",
                Department = "IT",
                Email = "sicelo@gmail.com",
                Contact = "+27 786575900"
            };

            var profileModel = new EmployeeProfileModel
            {

                FullName = employee.FullName,
                Department = employee.Department,
                Email = employee.Email,
                Contact = employee.Contact
            };

            return View(profileModel); // <-- now matches the view type
        
         
        }
        public IActionResult Dashboard()
        {
            // Demo employee until Firebase integration
            var emp = new Employee
            {
            
                FirstName = "Sicelo Mathonsi",
                Department = "IT",
                VerificationStatus = "Under Review",
                UploadedDocs = 2
            };
            return View(emp);
        }

        private readonly FirestoreDb _firestore;
        private readonly IWebHostEnvironment _webHostEnvironment;

       
        public EmployeeController(FirestoreDb firestore, IWebHostEnvironment webHostEnvironment)
        {
            _firestore = firestore;
            _webHostEnvironment = webHostEnvironment;
        }

        // List Employees
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var employeesRef = _firestore.Collection("Employees");
            var snapshot = await employeesRef.GetSnapshotAsync();

            var employee = snapshot.Documents
                .Select(doc => doc.ConvertTo<Employee>())
                .ToList();

            return View(employee);
        }

        [HttpPost]
public async Task<IActionResult> UpdateStatus(string id, string status)
{
    try
    {
        var docRef = _firestore.Collection("Employees").Document(id);

        // Update only the status field
        await docRef.UpdateAsync("Status", status);

        return Json(new { success = true, newStatus = status });
    }
    catch (Exception ex)
    {
        return Json(new { success = false, message = ex.Message });
    }
}

        // Student Details
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var docRef = _firestore.Collection("Employees").Document(id);
            var snapshot = await docRef.GetSnapshotAsync();

            if (!snapshot.Exists)
                return NotFound();

            var employee = snapshot.ConvertTo<Employee>();
            return View(employee);
        }

        // GET Create
        //[Authorize(Roles = "Admin,Student")]
        [HttpGet]
        public IActionResult Create()
        {
            return View(new ValidationSA());
        }

        // POST Create
        //[Authorize(Roles = "Admin,Student")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ValidationSA model)
        {
            if (!Validation.IsIdValid(model.IdNumber))
            {
                ModelState.AddModelError("Id Number", "Invalid South African ID number");
            }
            if (!Validation.IsSarsValid(model.sarsNumber))
            {
                ModelState.AddModelError("Sars tax Number", "Invalid South African Tax number");

            }
            if (Validation.IsUifValid(model.uifNumber))
            {
                ModelState.AddModelError("Uif Number", "Invalid South African Uif number");
            }
            if (!ModelState.IsValid)
            {
                _repo.AddValidationSA(model);
                return View(model);
            }
            HttpContext.Session.SetString("Step1Completed", "true");
            return RedirectToAction("Upload", "Documents");
        }

        // GET Edit
        //[Authorize(Roles = "Admin,Student")]
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var docRef = _firestore.Collection("Employees").Document(id);
            var snapshot = await docRef.GetSnapshotAsync();

            if (!snapshot.Exists)
                return NotFound();

            var employee = snapshot.ConvertTo<Employee>();
            return View(employee);
        }

        // POST Edit
        //[Authorize(Roles = "Admin,Student")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Employee employee, string photoName)
        {
            if (!ModelState.IsValid)
                return View(employee);

            // Handle File Upload
            if (HttpContext.Request.Form.Files.Count > 0)
            {
                var file = HttpContext.Request.Form.Files[0];
                string uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                // Delete old photo if exists
                if (!string.IsNullOrEmpty(photoName))
                {
                    var oldPath = Path.Combine(uploadPath, photoName);
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                using (var stream = new FileStream(Path.Combine(uploadPath, fileName), FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                employee.Photo = fileName;
            }
            else
            {
                employee.Photo = photoName;
            }

            // Update in Firebase
            var docRef = _firestore.Collection("Employee").Document(employee.IdNumber);
            await docRef.SetAsync(employee, SetOptions.Overwrite);

            return RedirectToAction(nameof(Index));
        }

        // GET Delete
        //[Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var docRef = _firestore.Collection("Employee").Document(id);
            var snapshot = await docRef.GetSnapshotAsync();

            if (!snapshot.Exists)
                return NotFound();

            var employee = snapshot.ConvertTo<Employee>();
            return View(employee);
        }

        // POST Delete
        //[Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var docRef = _firestore.Collection("Employees").Document(id);
            await docRef.DeleteAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}

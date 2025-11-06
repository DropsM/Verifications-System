using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EmployeeVerification.Models;
using Microsoft.AspNetCore.Authorization;
using Google.Cloud.Firestore;
using Microsoft.IdentityModel.Tokens;
using FireSharp.Response;
using FireSharp;
using System.Threading.Tasks;
using FireSharp.Interfaces;
using FireSharp.Response;

namespace EmployeeVerification.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ILogger<AdminController> _logger;
    private readonly FirestoreDb _firestore;
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly IFirebaseClient _firebaseClient;

    public AdminController(ILogger<AdminController> logger, FirestoreDb firestore, IWebHostEnvironment webHostEnvironment, IFirebaseClient firebaseClient)
    {
        _logger = logger;
        _firestore = firestore;
        _webHostEnvironment = webHostEnvironment;
        _firebaseClient = firebaseClient;
        _firebaseClient = firebaseClient;
    }

    [AllowAnonymous]
    //[Authorize]
    //[Authorize(Roles = "Admin")]

    public async Task<IActionResult> Dashboard()
    {
        var employeesRef = _firestore.Collection("Employees");
        var snapshot = await employeesRef.GetSnapshotAsync();

        var employee = snapshot.Documents
            .Select(doc => doc.ConvertTo<Employee>())
            .ToList();

        return View(employee);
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

    

    // POST Create
    //[Authorize(Roles = "Admin,Student")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Employee employee)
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

            using (var stream = new FileStream(Path.Combine(uploadPath, fileName), FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            employee.Photo = fileName;
        }
        else
        {
            employee.Photo = "DefaultPic.png";
        }
        //Convert EnrollmentDate to UTC
        employee.EnrollmentDate = employee.EnrollmentDate.ToUniversalTime();


        // Save to Firebase
        var employeeRef = _firestore.Collection("Employees");
        employee.IdNumber = Guid.NewGuid().ToString(); // Unique ID
        await employeeRef.Document(employee.IdNumber).SetAsync(employee);

        return RedirectToAction(nameof(Index));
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

    [AllowAnonymous]
    public async Task<IActionResult> EmployeeManagement(
    int page = 1,
    int pageSize = 5,
    string? search = null)
    {
        // Get data from Firestore
        var employeesRef = _firestore.Collection("Employees");
        var snapshot = await employeesRef.GetSnapshotAsync();

        var allEmployees = snapshot.Documents
            .Select(doc => doc.ConvertTo<Employee>())
            .ToList();

        //  Summary Stats 
        int totalEmployees = allEmployees.Count;
        int verifiedCount = allEmployees.Count(e =>
            !string.IsNullOrEmpty(e.Status) &&
            e.Status.Equals("Verified", StringComparison.OrdinalIgnoreCase));

        int rejectedCount = allEmployees.Count(e =>
            !string.IsNullOrEmpty(e.Status) &&
            e.Status.Equals("Rejected", StringComparison.OrdinalIgnoreCase));

        double approvalRate = totalEmployees > 0
            ? Math.Round((double)verifiedCount / totalEmployees * 100, 1)
            : 0;

        //  Unified Search (Status, EmployeeNo, Department) 
        if (!string.IsNullOrEmpty(search))
        {
            string term = search.Trim().ToLower();

            allEmployees = allEmployees.Where(e =>
                (!string.IsNullOrEmpty(e.Status) && e.Status.ToLower().Contains(term)) ||
                (e.EmployeeId.HasValue && e.EmployeeId.Value.ToString().ToLower().Contains(term)) ||
                (!string.IsNullOrEmpty(e.Department) && e.Department.ToLower().Contains(term))
            ).ToList();
        }

        //  Pagination 
        int filteredTotal = allEmployees.Count;
        int totalPages = (int)Math.Ceiling(filteredTotal / (double)pageSize);

        var pagedEmployees = allEmployees
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        //  Pass Data to View
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.Search = search;

        // Summary Stats
        ViewBag.TotalEmployees = totalEmployees;
        ViewBag.VerifiedEmployees = verifiedCount;
        ViewBag.RejectedEmployees = rejectedCount;
        ViewBag.ApprovalRate = approvalRate;

        // AJAX Support
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return PartialView("_EmployeesTable", pagedEmployees);
        }

        return View(pagedEmployees);
    }

    [AllowAnonymous]
    //[Authorize]
    public IActionResult EmployeeDetails()
    {
        return View();
    }

    [AllowAnonymous]
    //[Authorize]
    public IActionResult Reports()
    {
        return View();
    }

    [AllowAnonymous]
    //[Authorize]
    public IActionResult Notifications()
    {
        return View();
    }


    [HttpPost]
    public async Task<IActionResult> ApproveEmployee(string id)
    {
        if (string.IsNullOrEmpty(id))
            return BadRequest("Missing employee ID");

        try
        {
            // Retrieve employee data from Firebase
            FirebaseResponse response = await _firebaseClient.GetAsync($"Employees/{id}");
            var employee = response.ResultAs<Employee>();

            if (employee == null)
                return NotFound("Employee not found");

            // If already verified/rejected, ignore update
            if (employee.Status == "Verified" || employee.Status == "Rejected")
                return Ok();

            // Update status to Verified
            employee.Status = "Verified";
            await _firebaseClient.UpdateAsync($"Employees/{id}", employee);

            return Ok();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Approve Error: {ex.Message}");
            return StatusCode(500, "Error approving employee");
        }
    }

    [HttpPost]
    public async Task<IActionResult> RejectEmployee(string id)
    {
        if (string.IsNullOrEmpty(id))
            return BadRequest("Missing employee ID");

        try
        {
            // Retrieve employee data from Firebase
            FirebaseResponse response = await _firebaseClient.GetAsync($"Employees/{id}");
            var employee = response.ResultAs<Employee>();

            if (employee == null)
                return NotFound("Employee not found");

            // If already verified/rejected, ignore update
            if (employee.Status == "Verified" || employee.Status == "Rejected")
                return Ok();

            // Update status to Rejected
            employee.Status = "Rejected";
            await _firebaseClient.UpdateAsync($"Employees/{id}", employee);

            return Ok();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Reject Error: {ex.Message}");
            return StatusCode(500, "Error rejecting employee");
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

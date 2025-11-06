using Microsoft.AspNetCore.Mvc;
using EmployeeVerification.Models;

namespace EmployeeVerification.Controllers
{
    public class DocumentsController : Controller
    {
        public IActionResult Upload()
        {
            if (HttpContext.Session.GetString("Step1Completed") != "true")
            {
                return RedirectToAction("Create", "Employee");

            }
            var documents = new List<DocumentModel>
            {
                new DocumentModel { Title = "Certified ID Document" },
                new DocumentModel { Title = "Proof of Address" },
                new DocumentModel { Title = "Proof of Employment" },
                new DocumentModel { Title = "Tax Clearance" }
            };
            return View(documents);
        }

        [HttpPost]
        public IActionResult UploadDocument(IFormFile file, string title)
        {
            if (file != null && file.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var filePath = Path.Combine(uploadsFolder, file.FileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                ViewBag.Success = $"{file.FileName} uploaded successfully for '{title}'!";
            }
            else
            {
                ViewBag.Error = "No file selected.";
            }

            return RedirectToAction("Upload");
        }
    }
}


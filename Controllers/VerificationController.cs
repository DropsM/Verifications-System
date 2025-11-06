using Microsoft.AspNetCore.Mvc;
using EmployeeVerification.Models;

namespace EmployeeVerification.Controllers
{
    public class VerificationController : Controller
    {
        public IActionResult Track()
        {

            var model = new EmployeeVerificationStatusModel();
            return View(model); // ibheka Views/Verification/Track.cshtml
        }
    }
}

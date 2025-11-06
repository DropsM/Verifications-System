using Microsoft.AspNetCore.Mvc;
using EmployeeVerification.Models;

namespace EmployeeVerification.Controllers
{
    public class ProfileController : Controller
    {
        public IActionResult Index()
        {
            var model = new EmployeeProfileModel
            {
                FullName = "Miss Dangala",
                Department = "Finance",
                EmployeeId = "84329",
                Email = "gala@gmail.com",
                Contact = "+27 786575900",
                RsaId = "0104187891084",
                Location = "Bloemfontein",
                EmploymentHistory = new List<EmploymentHistoryModel>
                {
                    new EmploymentHistoryModel
                    {
                        Title = "Senior Finance",
                        Duration = "July 2025 – Present",
                        Department = "Finance Department"
                    },
                    new EmploymentHistoryModel
                    {
                        Title = "Junior Finance",
                        Duration = "July 2020 – Present",
                        Department = "Finance Department"
                    }
                }
            };

            return View(model);
        }
    }
}

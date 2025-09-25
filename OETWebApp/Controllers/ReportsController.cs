using Microsoft.AspNetCore.Mvc;

namespace OETWebApp.Controllers
{
    public class ReportsController : Controller
    {
        public IActionResult UsersReports()
        {
            return View();
        }
        public IActionResult Events()
        {
            return View();
        }
    }
}

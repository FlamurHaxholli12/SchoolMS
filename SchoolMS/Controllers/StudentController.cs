using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolMS.Helpers;

namespace SchoolMS.Controllers
{
    [Authorize(Roles = Roles.Student)]
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
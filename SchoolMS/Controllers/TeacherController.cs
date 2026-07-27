using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolMS.Helpers;

namespace SchoolMS.Controllers
{
    [Authorize(Roles = Roles.Teacher)]
    public class TeacherController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
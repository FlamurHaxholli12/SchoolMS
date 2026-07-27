using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolMS.Models;
using SchoolMS.Services;
using SchoolMS.ViewModels;

namespace SchoolMS.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly SchoolMSContext _context;
        private readonly PasswordService _passwordService;


        public UsersController(
            SchoolMSContext context,
            PasswordService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
        }



        public async Task<IActionResult> Index()
        {
            var users = await _context.Users
                .ToListAsync();

            return View(users);
        }




        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Students = await _context.Students
                .ToListAsync();

            ViewBag.Teachers = await _context.Teachers
                .ToListAsync();


            return View();
        }




        [HttpPost]
        public async Task<IActionResult> Create(
            CreateUserViewModel model)
        {

            if (!ModelState.IsValid)
            {
                return View(model);
            }



            var exists = await _context.Users
                .AnyAsync(x =>
                    x.Username == model.Username);


            if (exists)
            {
                ModelState.AddModelError(
                    "",
                    "Ky username ekziston.");

                return View(model);
            }




            var user = new User
            {
                Username = model.Username,

                Email = model.Email,

                PasswordHash =
        _passwordService.HashPassword(model.Password),

                Role = model.Role,

                StudentId = model.StudentId,

                TeacherId = model.TeacherId,

                IsActive = model.IsActive
            };



            _context.Users.Add(user);

            await _context.SaveChangesAsync();



            return RedirectToAction(nameof(Index));
        }
    }
}
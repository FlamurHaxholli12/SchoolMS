using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolMS.Helpers;
using SchoolMS.Models;
using SchoolMS.Services;
using SchoolMS.ViewModels;
using System.Security.Claims;

namespace SchoolMS.Controllers
{
    public class AccountController : Controller
    {
        private readonly SchoolMSContext _context;
        private readonly PasswordService _passwordService;

        public AccountController(
            SchoolMSContext context,
            PasswordService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                if (User.IsInRole(Roles.Admin))
                    return RedirectToAction("Index", "Admin");

                if (User.IsInRole(Roles.Teacher))
                    return RedirectToAction("Index", "Teacher");

                if (User.IsInRole(Roles.Student))
                    return RedirectToAction("Index", "Student");
            }

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction(nameof(Login));
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.Username == model.Username &&
                u.IsActive);

            if (user == null)
            {
                ModelState.AddModelError("", "Username ose Password gabim.");
                return View(model);
            }

            bool passwordValid = _passwordService.VerifyPassword(
                user.PasswordHash,
                model.Password);

            if (!passwordValid)
            {
                ModelState.AddModelError("", "Username ose Password gabim.");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("UserId", user.UserId.ToString())
            };

            // Claims shtesë
            if (user.TeacherId != null)
            {
                claims.Add(new Claim("TeacherId", user.TeacherId.ToString()!));
            }

            if (user.StudentId != null)
            {
                claims.Add(new Claim("StudentId", user.StudentId.ToString()!));
            }

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            if (user.Role == Roles.Admin)
            {
                return RedirectToAction("Index", "Admin");
            }

            if (user.Role == Roles.Teacher)
            {
                return RedirectToAction("Index", "Teacher");
            }

            if (user.Role == Roles.Student)
            {
                return RedirectToAction("Index", "Student");
            }

            return RedirectToAction("Index", "Home");
        }

        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
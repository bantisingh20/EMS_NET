using EMS_MVC.Models;
using EMS_MVC.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace EMS_MVC.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        public IActionResult Index()
        {
            return View();
        }

        //[HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (HttpContext.Session.GetString("JwtToken") != null)
                return RedirectToAction("Index", "Employee");
            
            ViewBag.ReturnUrl = returnUrl;
            return View(); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _authService.LoginAsync(model.Username, model.Password);

            if (result == null || !result.Success || string.IsNullOrEmpty(result.Data))
            {
                ModelState.AddModelError("", result?.Message ?? "Login failed.");
                return View(model);
            }

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(result.Data);

            var role = jwtToken.Claims
                   .FirstOrDefault(c => c.Type == "Role")
                   ?.Value;

            var EmployeeId = jwtToken.Claims
                   .FirstOrDefault(c => c.Type == "EmployeeId")
                   ?.Value;

            var FullName = jwtToken.Claims
                   .FirstOrDefault(c => c.Type == "FullName")
                   ?.Value;

            HttpContext.Session.SetString("JwtToken", result.Data);
            HttpContext.Session.SetString("EmployeeId", EmployeeId);
            HttpContext.Session.SetString("Username", FullName);
            HttpContext.Session.SetString("UserRole", role ?? "");

            return RedirectToAction("ListEmployee", "Employee");
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

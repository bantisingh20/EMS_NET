using EMS_MVC.Models;
using EMS_MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace EMS_MVC.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _empService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _empService = employeeService;
        }
        private string? GetToken() => HttpContext.Session.GetString("JwtToken");

        private IActionResult RedirectIfNotAuthenticated()
        {
            if (GetToken() == null)
                return RedirectToAction("Login", "Auth");
            return null!;
        }

        public IActionResult Index()
        {
            var redirect = RedirectIfNotAuthenticated();
            if (redirect != null) return redirect;

            return RedirectToAction("ListEmployee");
        }

        // GET API DATA AND SHOW THAT IN UI (API + VIEW)
        public async Task<IActionResult> ListEmployee()
        {
            var redirect = RedirectIfNotAuthenticated();
            if (redirect != null) return redirect;

            var employees = await _empService.GetEmployeesAsync(GetToken()!);
            ViewBag.Username = HttpContext.Session.GetString("Username");
            return View(employees);
        }

 
        public IActionResult CreateEmployee()
        {
            var redirect = RedirectIfNotAuthenticated();
            if (redirect != null) return redirect;
            return View(new EmployeeViewModel { HireDate = DateTime.Today });
        }


        // POST: /Employee/Create API
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEmployee( EmployeeViewModel model, int id = 0)
        {
            var redirect = RedirectIfNotAuthenticated();
            if (redirect != null) return redirect;

            if (!ModelState.IsValid)
                return View(model);

            if (string.IsNullOrWhiteSpace(model.PassWord) && id == 0)
            {
                ModelState.AddModelError("PassWord", "Password is required");
                return View(model);
            }

            var (success, message) =  id == 0 ? await _empService.CreateEmployeeAsync(model, GetToken()!)
                            : await _empService.UpdateEmployeeAsync(model, GetToken()!);
            if (!success)
            {
                ModelState.AddModelError("", message);
                return View(model);
            }
            string Type = id == 0 ? "created" : "updated";
            TempData["Success"] = "Employee created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Employee/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var redirect = RedirectIfNotAuthenticated();
            if (redirect != null) return redirect;

            var employee = await _empService.GetEmployeeAsync(id, GetToken()!);
            if (employee == null)
            {
                TempData["Error"] = "Employee not found.";
                return RedirectToAction(nameof(Index));
            }
            return View("CreateEmployee", employee);
            //return View(employee);
        }

        
        // GET: /Employee/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var redirect = RedirectIfNotAuthenticated();
            if (redirect != null) return redirect;

            var employee = await _empService.GetEmployeeAsync(id, GetToken()!);
            if (employee == null)
            {
                TempData["Error"] = "Employee not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(employee);
        }

        // POST: /Employee/DeleteEmployee/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var redirect = RedirectIfNotAuthenticated();
            if (redirect != null) return redirect;

            var (success, message) = await _empService.DeleteEmployeeAsync(id, GetToken()!);
            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction(nameof(Index));
        }

    }
}

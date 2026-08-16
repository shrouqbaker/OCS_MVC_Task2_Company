using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OCS_MVC_Task2_Company.Data;
using OCS_MVC_Task2_Company.Models;

namespace OCS_MVC_Task2_Company.Controllers
{
  
    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        public EmployeesController(ApplicationDbContext context,UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        [Authorize(Roles = "Manager")]
        public IActionResult Index(string name)
        {
            var employees = _context.Employee.Include(e => e.Department).AsQueryable();
            if (!string.IsNullOrEmpty(name))
            {
                employees = employees.Where(e => e.Name.Contains(name));
            }
            return View(employees.ToList());
        }
        [Authorize(Roles = "Manager")]
        public IActionResult Create()
        {
            ViewBag.departments = _context.Department.ToList();
            return View();
        }
        [Authorize(Roles = "Manager")]
        [HttpPost]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                var user = new IdentityUser
                {
                    UserName = employee.Email,
                    Email = employee.Email,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(user, employee.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Employee");

                    employee.UserId = user.Id;

                    _context.Employee.Add(employee);

                    await _context.SaveChangesAsync();

                    return RedirectToAction("Index");
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            ViewBag.Departments = _context.Department.ToList();

            return View(employee);
        }
        [Authorize(Roles = "Employee")]
        public IActionResult EmployeeDash ()
        {
            var userId = _userManager.GetUserId(User);

            var employee =_context.Employee
                .FirstOrDefault(e => e.UserId == userId);

            if (employee == null)
            {
                return NotFound();
            }

            var tasks = _context.TaskEmployee
                .Where(t => t.EmployeeId == employee.Id)
                .ToList();

            return View(tasks);
        }

    }
}
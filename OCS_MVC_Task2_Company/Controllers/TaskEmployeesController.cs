using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OCS_MVC_Task2_Company.Data;
using OCS_MVC_Task2_Company.Models;

namespace OCS_MVC_Task2_Company.Controllers
{
    public class TaskEmployeesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TaskEmployeesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var tasks = _context.TaskEmployee
                .Include(t => t.Employee)
                .ToList();

            return View(tasks);
        }
        public IActionResult Create()
        {
            ViewBag.Employees = _context.Employee.ToList();
            return View();
        }
        [HttpPost]
        public IActionResult Create(TaskEmployee taskEmployee)
        {
            if (ModelState.IsValid)
            {
                _context.TaskEmployee.Add(taskEmployee);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Employees = _context.Employee.ToList();
            return View(taskEmployee);
        }
    }
}
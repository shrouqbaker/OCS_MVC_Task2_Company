using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OCS_MVC_Task2_Company.Data;
using OCS_MVC_Task2_Company.Models;

namespace OCS_MVC_Task2_Company.Controllers
{
    public class ContactController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string Name, string Email, string Message)
        {
            if (string.IsNullOrEmpty(Name))
            {
                ModelState.AddModelError("Name", "Name is required");
            }

            if (string.IsNullOrEmpty(Email))
            {
                ModelState.AddModelError("Email", "Email is required");
            }

            if (string.IsNullOrEmpty(Message))
            {
                ModelState.AddModelError("Message", "Message is required");
            }

            if (!ModelState.IsValid)
            {
                return View();
            }

            ContactMessage message = new ContactMessage();

            message.Name = Name;
            message.Email = Email;
            message.Message = Message;
            message.Date = DateTime.Now;

            _context.ContactMessage.Add(message);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        [Authorize(Roles = "Manager")]
        public IActionResult Messages()
        {
            var messages = _context.ContactMessage.ToList();

            return View(messages);
        }
    }
}
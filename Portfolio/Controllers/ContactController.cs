using Microsoft.AspNetCore.Mvc;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Controllers
{
    public class ContactController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
      
        public IActionResult SendMessage(ContactMessage model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false });
            }

            _context.ContactMessages.Add(model);
            _context.SaveChanges();

            return Json(new { success = true });
        }

        // (اختياري) صفحة لعرض الرسائل - لاحقاً للإدارة
        public IActionResult Messages()
        {
            var messages = _context.ContactMessages
                .OrderByDescending(x => x.CreatedAt)
                .ToList();

            return View(messages);
        }
    }
}
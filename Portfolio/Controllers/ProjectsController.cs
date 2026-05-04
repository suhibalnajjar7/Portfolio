using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Controllers
{
    public class ProjectsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProjectsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===================== INDEX =====================
        public IActionResult Index()
        {
            var projects = _context.Projects.ToList();
            return View(projects);
        }

        // ===================== CREATE =====================
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Project project)
        {
            if (!ModelState.IsValid)
            {
                return View(project);
            }
            if (project.ImageFile != null)
            {
                string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid() + Path.GetExtension(project.ImageFile.FileName);
                string path = Path.Combine(folder, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await project.ImageFile.CopyToAsync(stream);
                }

                project.ImageUrl = "/images/" + fileName;
            }

            _context.Add(project);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Home");
        }

        // ===================== EDIT =====================
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var project = _context.Projects.Find(id);

            if (project == null)
                return NotFound();

            return View(project);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Project project)
        {

            var existing = await _context.Projects.FindAsync(project.Id);

            if (existing == null)
                return NotFound();

            existing.Title = project.Title;
            existing.Description = project.Description;
            existing.Category = project.Category;
            existing.GitHubUrl = project.GitHubUrl;
            existing.LiveDemoUrl = project.LiveDemoUrl;

            // صورة جديدة
            if (project.ImageFile != null)
            {
                string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid() + Path.GetExtension(project.ImageFile.FileName);
                string path = Path.Combine(folder, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await project.ImageFile.CopyToAsync(stream);
                }

                existing.ImageUrl = "/images/" + fileName;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Home");
        }

        // ===================== DETAILS (GALLERY) =====================
        public IActionResult Details(int id)
        {
            var project = _context.Projects
                .Include(p => p.Images)
                .FirstOrDefault(p => p.Id == id);

            if (project == null)
                return NotFound();

            return View(project);
        }

        // ===================== ADD IMAGE =====================
        [HttpGet]
        public IActionResult AddImage(int id)
        {
            ViewBag.ProjectId = id;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddImage(int projectId, IFormFile image)
        {
            if (image == null)
                return RedirectToAction("Details", new { id = projectId });

            string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string fileName = Guid.NewGuid() + Path.GetExtension(image.FileName);
            string path = Path.Combine(folder, fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            var img = new ProjectImage
            {
                ProjectId = projectId,
                ImageUrl = "/images/" + fileName
            };

            _context.ProjectImages.Add(img);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = projectId });
        }

        // ===================== DELETE PROJECT =====================
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var project = _context.Projects.Find(id);

            if (project == null)
                return NotFound();

            return View(project);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var project = await _context.Projects.FindAsync(id);

            if (project == null)
                return NotFound();

            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Home");
        }
    }
}
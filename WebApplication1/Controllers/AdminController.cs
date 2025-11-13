using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using VertoWebApp.Models;
using Microsoft.EntityFrameworkCore;

namespace VertoWebApp.Controllers
{
    public class AdminController : Controller
    {
        // Need database access and file system access for images
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public AdminController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // Show the login page
        public IActionResult Login()
        {
            return View();
        }

        // Process login form submission
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            // Check credentials - in production this should use proper authentication
            if (username == "admin" && password == "password123")
            {
                // Store login status in session
                HttpContext.Session.SetString("IsLoggedIn", "true");
                return RedirectToAction("Index");
            }

            ViewBag.Error = "Invalid login credentials";
            return View();
        }

        // Logout and clear session
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // Main admin dashboard - shows all content
        public IActionResult Index()
        {
            // Make sure user is logged in before showing admin area
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
                return RedirectToAction("Login");

            // Get all content from database, ordered by display order
            var contents = _context.HomeContents.OrderBy(c => c.DisplayOrder).ToList();
            return View(contents);
        }

        // Show the create new content form
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
                return RedirectToAction("Login");

            return View();
        }

        // Save new content to database
        [HttpPost]
        public async Task<IActionResult> Create(HomeContent content, IFormFile? imageFile)
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
                return RedirectToAction("Login");

            // If user uploaded an image, save it to the server
            if (imageFile != null && imageFile.Length > 0)
            {
                // Create uploads folder if it doesn't exist yet
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Generate unique filename so files don't overwrite each other
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                // Save the file to disk
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(fileStream);
                }

                // Store the path in database so we can display it later
                content.ImagePath = "/uploads/" + uniqueFileName;
            }

            if (ModelState.IsValid)
            {
                _context.Add(content);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Content created successfully!";
                return RedirectToAction("Index");
            }

            return View(content);
        }

        // Show edit form with existing content loaded
        public async Task<IActionResult> Edit(int? id)
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
                return RedirectToAction("Login");

            if (id == null) return NotFound();

            // Find the content item we want to edit
            var content = await _context.HomeContents.FindAsync(id);
            if (content == null) return NotFound();

            return View(content);
        }

        // Save changes when editing content
        [HttpPost]
        public async Task<IActionResult> Edit(int id, HomeContent content, IFormFile? imageFile)
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
                return RedirectToAction("Login");

            if (id != content.Id) return NotFound();

            // Check if user uploaded a new image
            if (imageFile != null && imageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Delete the old image if there was one
                if (!string.IsNullOrEmpty(content.ImagePath))
                {
                    var oldImagePath = Path.Combine(_environment.WebRootPath, content.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }

                // Save the new image
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(fileStream);
                }

                content.ImagePath = "/uploads/" + uniqueFileName;
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(content);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Content updated successfully!";
                    return RedirectToAction("Index");
                }
                catch (DbUpdateConcurrencyException)
                {
                    // Check if the record still exists
                    if (!ContentExists(content.Id))
                        return NotFound();
                    else
                        throw;
                }
            }

            return View(content);
        }

        // Delete content and its associated image
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
                return RedirectToAction("Login");

            var content = await _context.HomeContents.FindAsync(id);

            if (content != null)
            {
                // Delete the image file from disk if it exists
                if (!string.IsNullOrEmpty(content.ImagePath))
                {
                    var imagePath = Path.Combine(_environment.WebRootPath, content.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                // Remove from database
                _context.HomeContents.Remove(content);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Content deleted successfully!";
            }

            return RedirectToAction("Index");
        }

        // Helper method to check if content exists
        private bool ContentExists(int id)
        {
            return _context.HomeContents.Any(e => e.Id == id);
        }
    }
}
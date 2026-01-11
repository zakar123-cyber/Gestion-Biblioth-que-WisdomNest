using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.IO;

namespace GestionBibliotheque.Pages.pages_principal
{
    public class ProfileModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;

        public ProfileModel(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public string Username { get; set; } = "Utilisateur";
        public string ProfilePicPath { get; set; } = "/images/default-profile.png";

        [BindProperty]
        public IFormFile UploadedImage { get; set; }

        public void OnGet()
        {
            Username = HttpContext.Session.GetString("UserName") ?? "Utilisateur";
            
            // Check if user has a custom profile pic
            var userPicPath = Path.Combine(_environment.WebRootPath, "uploads", "profiles", $"{Username}.jpg");
            // Also check PNG just in case
            var userPicPng = Path.Combine(_environment.WebRootPath, "uploads", "profiles", $"{Username}.png");

            if (System.IO.File.Exists(userPicPath))
            {
                ProfilePicPath = $"/uploads/profiles/{Username}.jpg?v={DateTime.Now.Ticks}"; // Cache busting
            }
            else if (System.IO.File.Exists(userPicPng))
            {
                ProfilePicPath = $"/uploads/profiles/{Username}.png?v={DateTime.Now.Ticks}";
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Username = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(Username))
            {
                return RedirectToPage("/Index"); 
            }

            if (UploadedImage != null && UploadedImage.Length > 0)
            {
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "profiles");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Force save as .jpg for consistency with OnGet logic
                var filePath = Path.Combine(uploadsFolder, $"{Username}.jpg");

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await UploadedImage.CopyToAsync(fileStream);
                }
            }

            return RedirectToPage();
        }

        public IActionResult OnPostDeletePhoto()
        {
            Username = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(Username))
            {
                return RedirectToPage("/Index");
            }

            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "profiles");
            var filePathJpg = Path.Combine(uploadsFolder, $"{Username}.jpg");
            var filePathPng = Path.Combine(uploadsFolder, $"{Username}.png");

            if (System.IO.File.Exists(filePathJpg))
            {
                System.IO.File.Delete(filePathJpg);
            }
            if (System.IO.File.Exists(filePathPng))
            {
                System.IO.File.Delete(filePathPng);
            }

            return RedirectToPage();
        }
    }
}

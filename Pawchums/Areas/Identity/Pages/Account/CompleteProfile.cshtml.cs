using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pawchums.Areas.Identity.Data;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.UI.Services;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authorization;

namespace Pawchums.Areas.Identity.Pages.Account
{
    [Authorize]
    public class CompleteProfileModel : PageModel
    {
        private readonly UserManager<PawchumsUser> _userManager;
        private readonly IEmailSender _emailSender;
        private readonly IWebHostEnvironment _environment;

        public CompleteProfileModel(UserManager<PawchumsUser> userManager, IEmailSender emailSender, IWebHostEnvironment environment)
        {
            _userManager = userManager;
            _emailSender = emailSender;
            _environment = environment;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required]
            [Display(Name = "Profile Picture")]
            public IFormFile? ProfilePicture { get; set; }

            [Required]
            [Display(Name = "Experience")]
            public string? Experience { get; set; }

            [Required]
            [Display(Name = "Identity Document")]
            public IFormFile? IdentityDocument { get; set; }
            [Required]
            [Display(Name = "Upload Your Bank QR Scanner")]
            public IFormFile? QrScanner { get; set; }
            [Required]
            [Phone]
            [Display(Name ="Contact Number")]           
            public string? Contact_no { get; set; }
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound("Unable to load user.");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound("Unable to load user.");
            }

            // Save the uploaded files and update user properties
            if (Input.ProfilePicture != null)
            {
                user.ProfilePicture = await SaveFileAsync(Input.ProfilePicture);
            }

            if (Input.IdentityDocument != null)
            {
                user.IdentityDocument = await SaveFileAsync(Input.IdentityDocument);
            }
            if (Input.QrScanner != null)
            {
                user.QrScanner = await SaveFileAsync(Input.QrScanner);
            }
            user.Experience = Input.Experience;
            user.Contact_no = Input.Contact_no;
            user.ProfileCompleted = true;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return Page();
            }

            // Send email notification to admin
            var activationLink = Url.Action("ActivateRescuer", "Requestrescues", new { userId = user.Id }, protocol: HttpContext.Request.Scheme);
            var adminEmail = "rajneupane635@gmail.com";
            var subject = "New Rescuer Profile Verification Request";
            var body = $"A new rescuer has requested verification. Details:\n\n" +
                       $"Name: {user.FirstName} {user.LastName}\nExperience: {user.Experience}\n" +
                       $"Contact Number: {user.Contact_no}"+
                       $"Profile Picture: <a href='{user.ProfilePicture}'>View Profile Picture</a>\n" +
                       $"Identity Document: <a href='{user.IdentityDocument}'>View Identity Document</a>\n" +
                       $"QR Scanner: <a href='{user.QrScanner}'>View QR of Rescuer</a>\n" +
                       $"<a href='{activationLink}'>Click here to activate this user as a rescuer</a>\n" +
                       $"View details in the admin panel.";
            await _emailSender.SendEmailAsync(adminEmail, subject, body);

            return RedirectToPage("./RescuerVerificationPending");
        }

        private async Task<string> SaveFileAsync(IFormFile file)
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsFolder);
            var filePath = Path.Combine(uploadsFolder, file.FileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            var request = HttpContext.Request;
            var baseUrl = $"{request.Scheme}://{request.Host}";
            return $"{baseUrl}/uploads/{file.FileName}";
        }
    }
}

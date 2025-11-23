using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using Pawchums.Areas.Identity.Data;

namespace Pawchums.Areas.Identity.Pages.Account
{
    public class AdminLoginModel : PageModel
    {
        private readonly SignInManager<PawchumsUser> _signInManager;
        private readonly UserManager<PawchumsUser> _userManager;
        private readonly ILogger<AdminLoginModel> _logger;

        public AdminLoginModel(SignInManager<PawchumsUser> signInManager, UserManager<PawchumsUser> userManager, ILogger<AdminLoginModel> logger)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
        }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Email == "rajneupane635@gmail.com" && Password == "The-one-th@t-got-@w@y87")
            {
                var user = await _userManager.FindByEmailAsync(Email);
                if (user != null)
                {
                    var result = await _signInManager.PasswordSignInAsync(user, Password, isPersistent: false, lockoutOnFailure: false);
                    if (result.Succeeded)
                    {
                        _logger.LogInformation("Admin logged in.");
                        return RedirectToPage("/Index"); // Redirect to the desired page after successful login
                    }
                }
            }

            _logger.LogWarning("Invalid login attempt.");
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return Page();
        }
    }
}

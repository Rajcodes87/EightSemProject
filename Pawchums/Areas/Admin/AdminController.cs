using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Pawchums.Areas.Identity.Data;
using Pawchums.Areas.Identity.Services;
using System.Threading.Tasks;

namespace Pawchums.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<PawchumsUser> _userManager;
        private readonly IEmailSender _emailSender;

        public AdminController(UserManager<PawchumsUser> userManager,   EmailSender emailSender)
        {
            _userManager = userManager;
            _emailSender = emailSender;
        }

        public async Task<IActionResult> PendingRescuers()
        {
            var users = await _userManager.GetUsersInRoleAsync("User");
            var pendingRescuers = new List<PawchumsUser>();

            foreach (var user in users)
            {
                if (user.ProfileCompleted && !await _userManager.IsInRoleAsync(user, "Rescuer"))
                {
                    pendingRescuers.Add(user);
                }
            }

            return View(pendingRescuers);
        }

        public async Task<IActionResult> ApproveRescuer(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            await _userManager.AddToRoleAsync(user, "Rescuer");

            // Notify rescuer of approval
            await _emailSender.SendEmailAsync(user.Email, "Rescuer Role Approved",
                "Congratulations, your profile has been approved! You can now initiate rescue requests.");

            return RedirectToAction("PendingRescuers");
        }
    }
}

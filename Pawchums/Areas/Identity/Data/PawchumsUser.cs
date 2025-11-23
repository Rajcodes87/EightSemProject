using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace Pawchums.Areas.Identity.Data;

// Add profile data for application users by adding properties to the PawchumsUser class
public class PawchumsUser : IdentityUser
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    //properties for complete my profile option of rescuer.
    public string? ProfilePicture { get; set; }
    public string? Experience { get; set; }
    public string? IdentityDocument { get; set; }
    public string? QrScanner { get; set; }
    public string? Contact_no { get; set; }
    public bool ProfileCompleted { get; set; } = false;
    public int RescuesCompleted { get; set; }
}


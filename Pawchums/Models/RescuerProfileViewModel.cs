using System.ComponentModel.DataAnnotations;

namespace Pawchums.Models
{
    public class RescuerProfileViewModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ProfilePicture { get; set; }
        public string Experience { get; set; }
        public string ContactNo { get; set; }
        public string QrScanner { get; set; }
        public int RescuesCompleted { get; set; }
    }
}

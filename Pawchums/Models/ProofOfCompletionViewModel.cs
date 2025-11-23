using System.ComponentModel.DataAnnotations;
using Pawchums.Models;
namespace Pawchums.Models
{
    public class ProofOfCompletionViewModel
    {
        public Guid RescuerId { get; set; } // it is a request id or the post id
        [Required]
        [Display(Name ="Completion Picture")]
        public IFormFile? CompletionProofPicture { get; set; }
        [Required]
        [Display(Name = "Completion Date")]
        public DateTime? CompletionDate { get; set; }
        [Display(Name = "Description")]
        [Required]
        public string? CompletionDescription { get; set; }
    }
}

using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;

namespace Pawchums.Models
{
    public class RequestrescueViewModel
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Location { get; set; } = null!;
        public IFormFile Picture { get; set; } = null!;
        [Required]
        public string Description { get; set; } = null!;
        [Required]
        public int ContactNo { get; set; }
        [Required]
        public DateTime RequestDate { get; set; } // New property
        public string? Status { get; set; } // Add this property
        public string? RescuerId { get; set; }// to keep track of the rescuer who initiate the rescue

    }
}
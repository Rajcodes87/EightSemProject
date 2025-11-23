using System.ComponentModel.DataAnnotations;

namespace Pawchums.DTOs
{
    public class RequestRescueDto
    {
        public Guid Id { get; set; }       
        public string Title { get; set; }       
        public string Location { get; set; }
        public IFormFile Picture { get; set; }      
        public string Description { get; set; }
        public int ContactNo { get; set; }
        public bool IsComplete { get; set; }
    }
}

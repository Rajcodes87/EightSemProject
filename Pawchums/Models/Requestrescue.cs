using System;
using System.ComponentModel.DataAnnotations;
namespace Pawchums.Models;
public class Requestrescue
{
    public Guid Id { get; set; } // it is a request id or the post id
    public string Title { get; set; }
    public string Location { get; set; }
    public string Picture { get; set; }
    public string Description { get; set; }
    public int ContactNo { get; set; }
    public DateTime RequestDate { get; set; }   
    public  string? Status { get; set; }  
    public string? RescuerId { get; set; }   // to keep track of the rescuer who initiate the rescue

    // New properties for proof of completion
    public string? CompletionProofPicture { get; set; }
    public DateTime? CompletionDate { get; set; }
    public string? CompletionDescription { get; set; }
}

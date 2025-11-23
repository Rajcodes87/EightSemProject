using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pawchums.Api.Models;
    internal class RequestrescueViewModel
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
    public bool IsComplete { get; set; } = false;
    [Required]
    public DateTime RequestDate { get; set; } // New property
}


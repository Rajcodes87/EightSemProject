using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pawchums.Api.Models
{
    public class Requestrescue
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Location { get; set; }
        public string Picture { get; set; }
        public string Description { get; set; }
        public int ContactNo { get; set; }
        public bool IsComplete { get; set; }
        public DateTime RequestDate { get; set; }
    }
}

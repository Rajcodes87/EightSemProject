using Microsoft.EntityFrameworkCore;
using Pawchums.Api.Models;

namespace Pawchums.Api
{
    public class RequestRescueDbContext : DbContext
    {
        public RequestRescueDbContext(DbContextOptions<RequestRescueDbContext> options) : base(options)
        {
        }

        public DbSet<Requestrescue> Requestrescue { get; set; }
    }
}
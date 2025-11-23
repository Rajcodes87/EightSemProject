using Microsoft.EntityFrameworkCore;

using Pawchums.Models;
namespace Pawchums.Data;
    public class RequestRescueDbContext : DbContext
    {
        public RequestRescueDbContext(DbContextOptions<RequestRescueDbContext> options) : base(options) { }

        public DbSet<Requestrescue> Requestrescue { get; set; }
    }


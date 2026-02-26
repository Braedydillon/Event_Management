using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Registration.Models;

namespace RegAppFEB.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Registration.Models.Events> Events { get; set; } = default!;
        public DbSet<Registration.Models.Roles> Roles { get; set; } = default!;
    }
}

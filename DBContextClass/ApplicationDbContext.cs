using ApnaTiffinService.Model;
using Microsoft.EntityFrameworkCore;

namespace ApnaTiffinService.DBContextClass
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TiffinPlan> TiffinPlans { get; set; }
    }
}

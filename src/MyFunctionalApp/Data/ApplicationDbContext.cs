using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MyFunctionalApp.Models;

namespace MyFunctionalApp.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<MyFunctionalApp.Models.Student> Student { get; set; } = default!;
    }
}

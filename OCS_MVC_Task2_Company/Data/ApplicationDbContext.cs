using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OCS_MVC_Task2_Company.Models;

namespace OCS_MVC_Task2_Company.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employee { get; set; }
        public DbSet<Department> Department { get; set; }
        public DbSet<TaskEmployee> TaskEmployee { get; set; }
        public DbSet<ContactMessage> ContactMessage { get; set; }

    }
}

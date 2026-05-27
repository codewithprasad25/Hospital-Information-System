using Hospital_Information_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Hospital_Information_System.Data
{
    public class ApplicationDbContext : DbContext
    {
        // Constructor
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }

        // Patients Table
        public DbSet<Patient> Patients { get; set; }
    }
}
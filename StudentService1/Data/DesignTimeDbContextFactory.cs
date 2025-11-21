using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using StudentManagementSystem.Data;

namespace StudentManagementSystem.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<StudentsDbContext>
    {
        public StudentsDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<StudentsDbContext>();

            // Replace with your actual connection string
            var connectionString = "Server=DESKTOP-B7VEKIQ\\SQLEXPRESS;Database=StudentService_DB;Trusted_Connection=True;TrustServerCertificate=True;";
            optionsBuilder.UseSqlServer(connectionString);

            return new StudentsDbContext(optionsBuilder.Options);
        }
    }
}
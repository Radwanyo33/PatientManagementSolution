using Microsoft.EntityFrameworkCore;
using PatientManagementSolution.Models;
namespace PatientManagementSolution.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) 
        { 

        }
        public DbSet<PatientModel> Patients { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PatientModel>().HasData(
                new PatientModel
                {
                    Id = 1,
                    patientId = "PAT001",
                    patientName = "Sheuly Begum",
                    patientAge = 35,
                    patientGender = "Female",
                    patientMobileNumber = "01712345678",
                    createdAt = new DateTime(2025, 1, 1, 10, 0, 0, DateTimeKind.Utc),
                    updatedAt = new DateTime(2025, 1, 1, 10, 0, 0, DateTimeKind.Utc)
                },
                new PatientModel
                {
                    Id = 2,
                    patientId = "PAT002",
                    patientName = "Afroza Khanom",
                    patientAge = 28,
                    patientGender = "Female",
                    patientMobileNumber = "01898765432",
                    createdAt = new DateTime(2025, 2, 28, 18, 35, 0, DateTimeKind.Utc),
                    updatedAt = new DateTime(2025, 3, 12, 10, 0, 0, DateTimeKind.Utc)
                },
                new PatientModel
                {
                    Id = 3,
                    patientId = "PAT003",
                    patientName = "arefin Siddique",
                    patientAge = 45,
                    patientGender = "Male",
                    patientMobileNumber = "01945612378",
                    createdAt = new DateTime(2025, 3, 28, 18, 35, 0, DateTimeKind.Utc),
                    updatedAt = new DateTime(2025, 3, 31, 10, 0, 0, DateTimeKind.Utc)
                }
            );
            // Default constraints for new records
            modelBuilder.Entity<PatientModel>(entity =>
            {
                entity.Property(e => e.createdAt)
                      .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(e => e.updatedAt)
                      .HasDefaultValueSql("GETUTCDATE()");
            });
        }
    }
}

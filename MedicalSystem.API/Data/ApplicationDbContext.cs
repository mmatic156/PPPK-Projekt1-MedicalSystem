using Microsoft.EntityFrameworkCore;
using MedicalSystem.API.Models;

namespace MedicalSystem.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Disease> Diseases { get; set; }
        public DbSet<PatientDisease> PatientDiseases { get; set; }
        public DbSet<Medication> Medications { get; set; }
        public DbSet<Examination> Examinations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // OIB je unikatan
            modelBuilder.Entity<Patient>()
                .HasIndex(p => p.OIB)
                .IsUnique();

            // Ograničenje tipa pregleda na dozvoljene vrijednosti
            modelBuilder.Entity<Examination>()
                .Property(e => e.Type)
                .HasMaxLength(10);

            // Seed podataka - liječnici se dodaju samo pri inicijalizaciji
            modelBuilder.Entity<Doctor>().HasData(
                new Doctor { Id = 1, FirstName = "Ivan", LastName = "Horvat", Specialization = "Kardiologija" },
                new Doctor { Id = 2, FirstName = "Ana", LastName = "Kovač", Specialization = "Neurologija" },
                new Doctor { Id = 3, FirstName = "Marko", LastName = "Babić", Specialization = "Dermatologija" },
                new Doctor { Id = 4, FirstName = "Petra", LastName = "Novak", Specialization = "Oftalmologija" },
                new Doctor { Id = 5, FirstName = "Tomislav", LastName = "Jurić", Specialization = "Radiologija" }
            );
        }

        public override int SaveChanges()
        {
            ConvertDatesToUtc();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ConvertDatesToUtc();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void ConvertDatesToUtc()
        {
            foreach (var entry in ChangeTracker.Entries())
            {
                foreach (var property in entry.Properties)
                {
                    if (property.CurrentValue is DateTime dt && dt.Kind == DateTimeKind.Unspecified)
                    {
                        property.CurrentValue = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
                    }
                }
            }
        }
    }
}
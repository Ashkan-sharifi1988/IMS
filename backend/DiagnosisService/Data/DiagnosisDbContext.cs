using DiagnosisService.Models;
using Microsoft.EntityFrameworkCore;

namespace DiagnosisService.Data
{
    public class DiagnosisDbContext : DbContext
    {
        public DiagnosisDbContext(DbContextOptions<DiagnosisDbContext> options)
            : base(options)
        {
        }

        // DbSets for Diagnosis, DiseaseType, and Join Table
        public DbSet<Diagnosis> Diagnoses { get; set; }
        public DbSet<DiseaseType> DiseaseTypes { get; set; }
        public DbSet<DiagnosisDiseaseType> DiagnosisDiseaseTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Diagnosis entity
            modelBuilder.Entity<Diagnosis>(entity =>
            {
                entity.HasKey(d => d.DiagnosisID);

                entity.Property(d => d.Comment)
                    .IsRequired()
                    .HasMaxLength(1000);

                entity.Property(d => d.CreatorRole)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(d => d.Cost)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)");
            });

            // Configure DiseaseType entity
            modelBuilder.Entity<DiseaseType>(entity =>
            {
                entity.HasKey(dt => dt.DiseaseTypeID);

                entity.Property(dt => dt.Name)
                    .IsRequired()
                    .HasMaxLength(200);
            });

            // Configure DiagnosisDiseaseType (Join Table)
            modelBuilder.Entity<DiagnosisDiseaseType>(entity =>
            {
                entity.HasKey(ddt => ddt.DiagnosisDiseaseTypeID);

                entity.HasOne(ddt => ddt.Diagnosis)
                    .WithMany(d => d.DiagnosisDiseaseTypes)
                    .HasForeignKey(ddt => ddt.DiagnosisID)
                    .OnDelete(DeleteBehavior.Cascade); // Ensure cascade delete for join table

                entity.HasOne(ddt => ddt.DiseaseType)
                    .WithMany(dt => dt.DiagnosisDiseaseTypes)
                    .HasForeignKey(ddt => ddt.DiseaseTypeID)
                    .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete for DiseaseType
            });
        }
    }
}

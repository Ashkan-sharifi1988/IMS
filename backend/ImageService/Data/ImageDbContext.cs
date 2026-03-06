using ImageService.Models;
using Microsoft.EntityFrameworkCore;

namespace ImageService.Data
{
    public class ImageDbContext : DbContext
    {
        public ImageDbContext(DbContextOptions<ImageDbContext> options) : base(options)
        {
        }

        // Define DbSet properties for your models
        public DbSet<Image> Images { get; set; }
        public DbSet<ImageType> ImageTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure the Image model
            modelBuilder.Entity<Image>(entity =>
            {
                entity.HasKey(e => e.ImageID);

                entity.Property(e => e.ImageName)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(e => e.ImageURL)
                    .IsRequired();

                entity.HasOne(e => e.ImageType)
                    .WithMany(it => it.Images)
                    .HasForeignKey(e => e.ImageTypeID)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure the ImageType model
            modelBuilder.Entity<ImageType>(entity =>
            {
                entity.HasKey(it => it.ImageTypeID);

                entity.Property(it => it.Name)
                    .IsRequired()
                    .HasMaxLength(100);
            });
        }
    }
}

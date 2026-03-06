using Microsoft.EntityFrameworkCore;
using ImageService.Models;
using ImageService.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace ImageService.Repositories
{
    
    public class ImageRepository : IImageRepository
    {
        private readonly ImageDbContext _context;

        public ImageRepository(ImageDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Image>> GetAllImagesAsync()
        {
            return await _context.Images
                .Include(i => i.ImageType)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }

        public async Task<Image> GetImageByIdAsync(long id)
        {
            return await _context.Images
                .Include(i => i.ImageType)
                .FirstOrDefaultAsync(i => i.ImageID == id);
        }

        public async Task<IEnumerable<Image>> GetImagesByCreatorAsync(long creatorId)
        {
            return await _context.Images
                .Include(i => i.ImageType)
                .Where(i => i.CreatedBy == creatorId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Image>> GetImagesByPatientIdAsync(long patientId)
        {
            return await _context.Images
                .Include(i => i.ImageType)
                .Where(i => i.PatientID == patientId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Image>> GetImagesByDoctorIdAsync(long doctorId)
        {
            return await _context.Images
                .Include(i => i.ImageType)
                .Where(i => i.DoctorID == doctorId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Image>> GetImagesByRadiologistIdAsync(long radiologistId)
        {
            return await _context.Images
                .Include(i => i.ImageType)
                .Where(i => i.RadiologistID == radiologistId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }

        public async Task AddImageAsync(Image image)
        {
            await _context.Images.AddAsync(image);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateImageAsync(Image image)
        {
            _context.Entry(image).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteImageAsync(long id)
        {
            var image = await _context.Images.FindAsync(id);
            if (image != null)
            {
                _context.Images.Remove(image);
                await _context.SaveChangesAsync();
            }
        }

    public async Task<IEnumerable<ImageType>> GetAllImageTypesAsync()
    {
        return await _context.ImageTypes.ToListAsync();
    }
    }
}
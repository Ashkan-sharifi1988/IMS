using Microsoft.EntityFrameworkCore;
using ImageService.Models;
using ImageService.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace ImageService.Repositories
{
    public interface IImageRepository
    {
        Task<IEnumerable<Image>> GetAllImagesAsync();
        Task<Image> GetImageByIdAsync(long id);
        Task<IEnumerable<Image>> GetImagesByCreatorAsync(long creatorId);
        Task<IEnumerable<Image>> GetImagesByPatientIdAsync(long patientId);
        Task<IEnumerable<Image>> GetImagesByDoctorIdAsync(long doctorId);
        Task<IEnumerable<Image>> GetImagesByRadiologistIdAsync(long radiologistId);
        Task AddImageAsync(Image image);
        Task UpdateImageAsync(Image image);
        Task DeleteImageAsync(long id);
           
    Task<IEnumerable<ImageType>> GetAllImageTypesAsync();
    }

   

}
using ImageService.Data;
using ImageService.DTOs;
using ImageService.Models;
using ImageService.Repositories;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ImageService.Services
{
    public interface IImageService
    {
        Task<IEnumerable<ImageDTO>> GetAllImagesAsync();
        Task<ImageDTO> GetImageByIdAsync(long id);
        Task AddImageAsync(Stream fileStream, string fileName, ImageCreateDTO imageDTO);
        Task UpdateImageAsync(long id, Stream fileStream, string fileName, ImageCreateDTO imageDTO);
        Task DeleteImageAsync(long id);
        Task<IEnumerable<ImageDTO>> GetImagesByPatientIdAsync(long patientId);
        Task<IEnumerable<ImageDTO>> GetImagesByDoctorIdAsync(long doctorId);
        Task<IEnumerable<ImageDTO>> GetImagesByRadiologistIdAsync(long radiologistId);
        Task<IEnumerable<ImageDTO>> GetImagesByCreatorAsync(long creatorId);

          Task<IEnumerable<ImageTypeDTO>> GetAllImageTypesAsync();
    }

   
}
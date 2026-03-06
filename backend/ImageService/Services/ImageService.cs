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
 

    public class ImageService : IImageService
    {
        private readonly IImageRepository _repository;
        private readonly IFileService _fileService;
        private readonly ImageDbContext _dbContext;

        public ImageService(
            IImageRepository repository,
            IFileService fileService,
            ImageDbContext dbContext)
        {
            _repository = repository;
            _fileService = fileService;
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<ImageDTO>> GetAllImagesAsync()
        {
            var images = await _repository.GetAllImagesAsync();
            return images.Select(MapToDTO);
        }

        public async Task<ImageDTO> GetImageByIdAsync(long id)
        {
            var image = await _repository.GetImageByIdAsync(id);
            return image == null ? null : MapToDTO(image);
        }

        public async Task<IEnumerable<ImageDTO>> GetImagesByCreatorAsync(long creatorId)
        {
         

            var images = await _repository.GetImagesByCreatorAsync(creatorId);
            return images.Select(MapToDTO);
        }

        public async Task<IEnumerable<ImageDTO>> GetImagesByPatientIdAsync(long patientId)
        {
            var images = await _repository.GetImagesByPatientIdAsync(patientId);
            return images.Select(MapToDTO);
        }

        public async Task<IEnumerable<ImageDTO>> GetImagesByDoctorIdAsync(long doctorId)
        {
            var images = await _repository.GetImagesByDoctorIdAsync(doctorId);
            return images.Select(MapToDTO);
        }

        public async Task<IEnumerable<ImageDTO>> GetImagesByRadiologistIdAsync(long radiologistId)
        {
            var images = await _repository.GetImagesByRadiologistIdAsync(radiologistId);
            return images.Select(MapToDTO);
        }

        public async Task AddImageAsync(Stream fileStream, string fileName, ImageCreateDTO imageDTO)
        {
            using var transaction = await _dbContext.Database.BeginTransactionAsync();
            try
            {
                // Upload image using file service
                var imageUrl = await _fileService.UploadFileAsync(fileStream, fileName);

                // Map DTO to Entity
                var image = new Image
                {
                    ImageName = imageDTO.ImageName,
                     Description = imageDTO.Description,
                    ImageURL = imageUrl,
                    ImageTypeID = imageDTO.ImageTypeID,
                   
                    PatientID = imageDTO.PatientID,
                    RadiologistID = imageDTO.RadiologistID,
                    DoctorID = imageDTO.DoctorID,
                    CreatedBy = imageDTO.CreatedBy,
                    Cost=imageDTO.Cost,
                    
                   
                   
                };

                // Save image to database
               await _repository.AddImageAsync(image);
                await transaction.CommitAsync();

                
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception("Failed to add image", ex);
            }
        }

 public async Task UpdateImageAsync(long id, Stream? fileStream, string? fileName, ImageCreateDTO imageDTO)
{
    using var transaction = await _dbContext.Database.BeginTransactionAsync();
    try
    {
        // Retrieve existing image
        var existingImage = await _repository.GetImageByIdAsync(id);
        if (existingImage == null) throw new KeyNotFoundException($"Image with ID {id} not found");

        // Only handle file upload if a new file is provided
        if (fileStream != null && fileName != null)
        {
            // Delete the old file using file service
            await _fileService.DeleteFileAsync(existingImage.ImageURL);

            // Upload new file using file service
            var newImageUrl = await _fileService.UploadFileAsync(fileStream, fileName);
            existingImage.ImageURL = newImageUrl;
        }

        // Update entity with new values
        existingImage.ImageName = imageDTO.ImageName;
        existingImage.ImageTypeID = imageDTO.ImageTypeID;
        existingImage.Description = imageDTO.Description;
        existingImage.PatientID = imageDTO.PatientID;
        existingImage.RadiologistID = imageDTO.RadiologistID;
        existingImage.DoctorID = imageDTO.DoctorID;
        existingImage.CreatedBy = imageDTO.CreatedBy;
        existingImage.Cost = imageDTO.Cost;

        // Save changes
        await _repository.UpdateImageAsync(existingImage);
        await transaction.CommitAsync();
    }
    catch (Exception ex)
    {
        await transaction.RollbackAsync();
        throw new Exception($"Failed to update image with ID {id}", ex);
    }
}

        public async Task DeleteImageAsync(long id)
        {
            using var transaction = await _dbContext.Database.BeginTransactionAsync();
            try
            {
                // Retrieve the image
                var image = await _repository.GetImageByIdAsync(id);
                if (image == null) throw new KeyNotFoundException($"Image with ID {id} not found");

                // Delete the file using file service
                await _fileService.DeleteFileAsync(image.ImageURL);

                // Delete the entry from the database
                await _repository.DeleteImageAsync(id);
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception($"Failed to delete image with ID {id}", ex);
            }
        }

 // Service Method: Map ImageType entities to DTO
public async Task<IEnumerable<ImageTypeDTO>> GetAllImageTypesAsync()
{
    var imageTypes = await _repository.GetAllImageTypesAsync();
    return imageTypes.Select(it => new ImageTypeDTO
    {
        Id = it.ImageTypeID,
        Name = it.Name
    });
}

        private static ImageDTO MapToDTO(Image image)
        {
            return new ImageDTO
            {
                ImageID = image.ImageID,
                ImageName = image.ImageName,
                ImageURL = image.ImageURL,
                ImageTypeID = image.ImageTypeID,
                ImageTypeName = image.ImageType?.Name,
                PatientID = image.PatientID,
                RadiologistID = image.RadiologistID,
                DoctorID = image.DoctorID,
                CreatedAt = image.CreatedAt,
                CreatedBy = image.CreatedBy,
              
                Description = image.Description,
                Cost=image.Cost,
                
            };
        }
    }
}
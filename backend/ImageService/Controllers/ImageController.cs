using ImageService.DTOs;
using ImageService.Services;
using ImageService.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace ImageService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ImageController : ControllerBase
    {
        private readonly IImageService _imageService;

        public ImageController(IImageService imageService)
        {
            _imageService = imageService;
        }

        [HttpGet("list")]
        public async Task<ActionResult<IEnumerable<ImageDTO>>> GetAllImages()
        {
            try
            {
                var images = await _imageService.GetAllImagesAsync();
                return Ok(images);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ImageDTO>> GetImageById(long id)
        {
            try
            {
                var image = await _imageService.GetImageByIdAsync(id);
                if (image == null) return NotFound($"Image with ID {id} not found");

                return Ok(image);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("by-creator/{creatorId}")]
        public async Task<ActionResult<IEnumerable<ImageDTO>>> GetImagesByCreator(long creatorId)
        {
            try
            {
                var images = await _imageService.GetImagesByCreatorAsync(creatorId);
                return Ok(images);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("by-patient/{patientId}")]
        public async Task<ActionResult<IEnumerable<ImageDTO>>> GetImagesByPatientId(long patientId)
        {
            try
            {
                var images = await _imageService.GetImagesByPatientIdAsync(patientId);
                return Ok(images);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("by-doctor/{doctorId}")]
        public async Task<ActionResult<IEnumerable<ImageDTO>>> GetImagesByDoctorId(long doctorId)
        {
            try
            {
                var images = await _imageService.GetImagesByDoctorIdAsync(doctorId);
                return Ok(images);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("by-radiologist/{radiologistId}")]
        public async Task<ActionResult<IEnumerable<ImageDTO>>> GetImagesByRadiologistId(long radiologistId)
        {
            try
            {
                var images = await _imageService.GetImagesByRadiologistIdAsync(radiologistId);
                return Ok(images);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

[HttpPost("Add")]
public async Task<ActionResult> AddImage(IFormFile file, [FromForm] ImageCreateDTO imageDTO)
{
    if (file == null || file.Length == 0)
        return BadRequest("File cannot be null or empty");

    if (imageDTO == null)
        return BadRequest("Image details are required");

    try
    {
        using var fileStream = file.OpenReadStream();

        // Add the image 
        await _imageService.AddImageAsync(fileStream, file.FileName, imageDTO);

         return StatusCode(StatusCodes.Status201Created, "Image added successfully.");
    }
    catch (Exception ex)
    {
        return StatusCode(500, ex.Message);
    }
}

    [HttpPut("{id}")]
public async Task<ActionResult> UpdateImage(long id, IFormFile? file, [FromForm] ImageCreateDTO imageDTO)
{
    try
    {
        Stream? fileStream = null;
        string? fileName = null;

        if (file != null && file.Length > 0)
        {
            fileStream = file.OpenReadStream();
            fileName = file.FileName;
        }

        await _imageService.UpdateImageAsync(id, fileStream, fileName, imageDTO);
        
        if (fileStream != null)
        {
            await fileStream.DisposeAsync();
        }

        return NoContent();
    }
    catch (KeyNotFoundException ex)
    {
        return NotFound(ex.Message);
    }
    catch (Exception ex)
    {
        return StatusCode(500, ex.Message);
    }
}

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteImage(long id)
        {
            try
            {
                await _imageService.DeleteImageAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

            [HttpGet("types")]
    public async Task<ActionResult<IEnumerable<ImageType>>> GetAllImageTypes()
    {
        try
        {
            var imageTypes = await _imageService.GetAllImageTypesAsync();
            return Ok(imageTypes);
        }
        catch
        {
            return StatusCode(500, "An error occurred while retrieving image types.");
        }
    }
    }
}

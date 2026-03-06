using DiagnosisService.DTOs;
using DiagnosisService.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DiagnosisService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DiagnosisController : ControllerBase
    {
        private readonly IDiagnosisService _diagnosisService;

        public DiagnosisController(IDiagnosisService diagnosisService)
        {
            _diagnosisService = diagnosisService;
        }

        // Retrieve all diagnoses
        [HttpGet("list")]
        public async Task<ActionResult<IEnumerable<DiagnosisDTO>>> GetAllDiagnoses()
        {
            try
            {
                var diagnoses = await _diagnosisService.GetAllDiagnosesAsync();
                return Ok(diagnoses);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // Retrieve a diagnosis by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<DiagnosisDTO>> GetDiagnosisById(long id)
        {
            try
            {
                var diagnosis = await _diagnosisService.GetDiagnosisByIdAsync(id);
                if (diagnosis == null) return NotFound($"Diagnosis with ID {id} not found");
                return Ok(diagnosis);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // Retrieve diagnoses by PatientID
        [HttpGet("by-patient/{patientId}")]
        public async Task<ActionResult<IEnumerable<DiagnosisDTO>>> GetDiagnosesByPatientId(long patientId)
        {
            try
            {
                var diagnoses = await _diagnosisService.GetDiagnosesByPatientIdAsync(patientId);
                return Ok(diagnoses);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // Retrieve diagnoses by CreatorID
        [HttpGet("by-creator/{creatorId}")]
        public async Task<ActionResult<IEnumerable<DiagnosisDTO>>> GetDiagnosesByCreatorId(long creatorId)
        {
            try
            {
                var diagnoses = await _diagnosisService.GetDiagnosesByCreatorIdAsync(creatorId);
                return Ok(diagnoses);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

  // Retrieve diagnoses by ImageID
        [HttpGet("by-image/{imageId}")]
public async Task<ActionResult<IEnumerable<DiagnosisDTO>>> GetDiagnosesByImageId(long imageId)
{
    try
    {
        var diagnoses = await _diagnosisService.GetDiagnosesByImageIdAsync(imageId);
        return Ok(diagnoses);
    }
    catch (Exception ex)
    {
        return StatusCode(500, ex.Message);
    }
}

        // Add a new diagnosis
        [HttpPost("Add")]
        public async Task<ActionResult> AddDiagnosis([FromBody] DiagnosisCreateDTO diagnosisDTO)
        {
            if (diagnosisDTO == null)
                return BadRequest("Diagnosis data is required");

            try
            {
                await _diagnosisService.AddDiagnosisAsync(diagnosisDTO);
                return StatusCode(201, "Diagnosis added successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // Update an existing diagnosis
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateDiagnosis(long id, [FromBody] DiagnosisCreateDTO diagnosisDTO)
        {
            if (diagnosisDTO == null)
                return BadRequest("Diagnosis data is required");

            try
            {
                await _diagnosisService.UpdateDiagnosisAsync(id, diagnosisDTO);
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

        // Delete a diagnosis
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDiagnosis(long id)
        {
            try
            {
                await _diagnosisService.DeleteDiagnosisAsync(id);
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

        [HttpGet("DiseaseTypes")]
    public async Task<ActionResult<IEnumerable<DiseaseTypeDto>>> GetAllDiseaseTypes()
    {
        try
        {
            var diseaseTypes = await _diagnosisService.GetAllDiseaseTypesAsync();
            return Ok(diseaseTypes);
        }
        catch (Exception ex)
        {
            // Log the exception
            return StatusCode(500, "An error occurred while retrieving disease types");
        }
    }

    [HttpGet("DiseaseTypeSearch")]
    public async Task<ActionResult<IEnumerable<DiseaseTypeDto>>> SearchDiseaseType([FromQuery] string? query)
    {
        try
        {
            var diseaseTypes = await _diagnosisService.SearchDiseaseTypeAsync(query);
            return Ok(diseaseTypes);
        }
        catch (Exception ex)
        {
            // Log the exception
            return StatusCode(500, "An error occurred while searching disease types");
        }
    }
    }
}

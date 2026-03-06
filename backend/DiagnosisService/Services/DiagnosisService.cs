using DiagnosisService.DTOs;
using DiagnosisService.Models;
using DiagnosisService.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DiagnosisService.Services
{
    public class DiagnosisService : IDiagnosisService
    {
        private readonly IDiagnosisRepository _repository;

        public DiagnosisService(IDiagnosisRepository repository)
        {
            _repository = repository;
        }

        // Retrieve all diagnoses
        public async Task<IEnumerable<DiagnosisDTO>> GetAllDiagnosesAsync()
        {
            var diagnoses = await _repository.GetAllDiagnosesAsync();
            return diagnoses.Select(MapToDTO);
        }

        // Retrieve a diagnosis by ID
        public async Task<DiagnosisDTO> GetDiagnosisByIdAsync(long id)
        {
            var diagnosis = await _repository.GetDiagnosisByIdAsync(id);
            return diagnosis == null ? null : MapToDTO(diagnosis);
        }

        // Retrieve diagnoses by PatientID
        public async Task<IEnumerable<DiagnosisDTO>> GetDiagnosesByPatientIdAsync(long patientId)
        {
            var diagnoses = await _repository.GetDiagnosesByPatientIdAsync(patientId);
            return diagnoses.Select(MapToDTO);
        }

        // Retrieve diagnoses by CreatorID
        public async Task<IEnumerable<DiagnosisDTO>> GetDiagnosesByCreatorIdAsync(long creatorId)
        {
            var diagnoses = await _repository.GetDiagnosesByCreatorIdAsync(creatorId);
            return diagnoses.Select(MapToDTO);
        }
// Retrieve diagnoses by ImageID
public async Task<IEnumerable<DiagnosisDTO>> GetDiagnosesByImageIdAsync(long imageId)
{
    var diagnoses = await _repository.GetDiagnosesByImageIdAsync(imageId);
    return diagnoses.Select(MapToDTO);
}
        // Add a new diagnosis
        public async Task AddDiagnosisAsync(DiagnosisCreateDTO diagnosisDTO)
        {
            var diagnosis = new Diagnosis
            {
                ImageID = diagnosisDTO.ImageID,
                PatientID = diagnosisDTO.PatientID,
                Comment = diagnosisDTO.Comment,
                CreatorID = diagnosisDTO.CreatorID,
                CreatorRole = diagnosisDTO.CreatorRole,
                Cost = diagnosisDTO.Cost
            };

            await _repository.AddDiagnosisAsync(diagnosis, diagnosisDTO.DiseaseTypeIDs);
        }

        // Update an existing diagnosis
        public async Task UpdateDiagnosisAsync(long id, DiagnosisCreateDTO diagnosisDTO)
        {
            var existingDiagnosis = await _repository.GetDiagnosisByIdAsync(id);
            if (existingDiagnosis == null)
                throw new KeyNotFoundException("Diagnosis not found");

            existingDiagnosis.Comment = diagnosisDTO.Comment;
            existingDiagnosis.CreatorRole = diagnosisDTO.CreatorRole;
            existingDiagnosis.Cost = diagnosisDTO.Cost;

            await _repository.UpdateDiagnosisAsync(existingDiagnosis, diagnosisDTO.DiseaseTypeIDs);
        }

        // Delete a diagnosis
        public async Task DeleteDiagnosisAsync(long id)
        {
            await _repository.DeleteDiagnosisAsync(id);
        }

           public async Task<IEnumerable<DiseaseTypeDto>> GetAllDiseaseTypesAsync()
    {
        var diseaseTypes = await _repository.GetAllDiseaseTypesAsync();
        return diseaseTypes.Select(dt => new DiseaseTypeDto 
        { 
            Id = dt.DiseaseTypeID, 
            Name = dt.Name 
        });
    }

    public async Task<IEnumerable<DiseaseTypeDto>> SearchDiseaseTypeAsync(string query)
    {
        var diseaseTypes = await _repository.SearchDiseaseTypeAsync(query);
        return diseaseTypes.Select(dt => new DiseaseTypeDto 
        { 
            Id = dt.DiseaseTypeID, 
            Name = dt.Name 
        });
    }

        // Helper to map Diagnosis to DiagnosisDTO
        private DiagnosisDTO MapToDTO(Diagnosis diagnosis)
        {
            return new DiagnosisDTO
            {
                DiagnosisID = diagnosis.DiagnosisID,
                ImageID = diagnosis.ImageID,
                PatientID = diagnosis.PatientID,
                Comment = diagnosis.Comment,
                CreatorID = diagnosis.CreatorID,
                CreatorRole = diagnosis.CreatorRole,
                CreatedAt = diagnosis.CreatedAt,
                DiseaseTypeNames = diagnosis.DiagnosisDiseaseTypes.Select(ddt => ddt.DiseaseType.Name).ToList(),
                Cost = diagnosis.Cost
            };
        }
    }
}

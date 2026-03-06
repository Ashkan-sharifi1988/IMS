using DiagnosisService.Data;
using DiagnosisService.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DiagnosisService.Repositories
{
    public class DiagnosisRepository : IDiagnosisRepository
    {
        private readonly DiagnosisDbContext _dbContext;

        public DiagnosisRepository(DiagnosisDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Retrieve all diagnoses
        public async Task<IEnumerable<Diagnosis>> GetAllDiagnosesAsync()
        {
            return await _dbContext.Diagnoses
                .Include(d => d.DiagnosisDiseaseTypes)
                .ThenInclude(ddt => ddt.DiseaseType)
                .ToListAsync();
        }

        // Retrieve a diagnosis by ID
        public async Task<Diagnosis> GetDiagnosisByIdAsync(long id)
        {
            return await _dbContext.Diagnoses
                .Include(d => d.DiagnosisDiseaseTypes)
                .ThenInclude(ddt => ddt.DiseaseType)
                .FirstOrDefaultAsync(d => d.DiagnosisID == id);
        }

        // Retrieve diagnoses by PatientID
        public async Task<IEnumerable<Diagnosis>> GetDiagnosesByPatientIdAsync(long patientId)
        {
            return await _dbContext.Diagnoses
                .Include(d => d.DiagnosisDiseaseTypes)
                .ThenInclude(ddt => ddt.DiseaseType)
                .Where(d => d.PatientID == patientId)
                .ToListAsync();
        }

        // Retrieve diagnoses by CreatorID
        public async Task<IEnumerable<Diagnosis>> GetDiagnosesByCreatorIdAsync(long creatorId)
        {
            return await _dbContext.Diagnoses
                .Include(d => d.DiagnosisDiseaseTypes)
                .ThenInclude(ddt => ddt.DiseaseType)
                .Where(d => d.CreatorID == creatorId)
                .ToListAsync();
        }

  // Retrieve diagnoses by ImageID
        public async Task<IEnumerable<Diagnosis>> GetDiagnosesByImageIdAsync(long imageId)
{
    return await _dbContext.Diagnoses
        .Include(d => d.DiagnosisDiseaseTypes)
        .ThenInclude(ddt => ddt.DiseaseType)
        .Where(d => d.ImageID == imageId)
        .ToListAsync();
}

        // Add a new diagnosis
        public async Task AddDiagnosisAsync(Diagnosis diagnosis, List<long> diseaseTypeIds)
        {
            await _dbContext.Diagnoses.AddAsync(diagnosis);
            await _dbContext.SaveChangesAsync();

            foreach (var diseaseTypeId in diseaseTypeIds)
            {
                var relation = new DiagnosisDiseaseType
                {
                    DiagnosisID = diagnosis.DiagnosisID,
                    DiseaseTypeID = diseaseTypeId
                };
                await _dbContext.DiagnosisDiseaseTypes.AddAsync(relation);
            }

            await _dbContext.SaveChangesAsync();
        }

        // Update an existing diagnosis
        public async Task UpdateDiagnosisAsync(Diagnosis diagnosis, List<long> diseaseTypeIds)
        {
            var existingRelations = _dbContext.DiagnosisDiseaseTypes
                .Where(ddt => ddt.DiagnosisID == diagnosis.DiagnosisID);
            _dbContext.DiagnosisDiseaseTypes.RemoveRange(existingRelations);

            foreach (var diseaseTypeId in diseaseTypeIds)
            {
                var relation = new DiagnosisDiseaseType
                {
                    DiagnosisID = diagnosis.DiagnosisID,
                    DiseaseTypeID = diseaseTypeId
                };
                await _dbContext.DiagnosisDiseaseTypes.AddAsync(relation);
            }

            _dbContext.Diagnoses.Update(diagnosis);
            await _dbContext.SaveChangesAsync();
        }

        // Delete a diagnosis by ID
        public async Task DeleteDiagnosisAsync(long id)
        {
            var diagnosis = await GetDiagnosisByIdAsync(id);
            if (diagnosis == null) return;

            var relations = _dbContext.DiagnosisDiseaseTypes
                .Where(ddt => ddt.DiagnosisID == id);
            _dbContext.DiagnosisDiseaseTypes.RemoveRange(relations);

            _dbContext.Diagnoses.Remove(diagnosis);
            await _dbContext.SaveChangesAsync();
        }


           public async Task<IEnumerable<DiseaseType>> GetAllDiseaseTypesAsync()
        {
            return await _dbContext.DiseaseTypes.OrderBy(dt => dt.Name).ToListAsync();
        }
         public async Task<IEnumerable<DiseaseType>> SearchDiseaseTypeAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return await GetAllDiseaseTypesAsync();

            return await _dbContext.DiseaseTypes
                .Where(dt => dt.Name.Contains(query))
                .OrderBy(dt => dt.Name)
                .ToListAsync();
        }
    }
}

using DiagnosisService.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DiagnosisService.Services
{
    public interface IDiagnosisService
    {
        Task<IEnumerable<DiagnosisDTO>> GetAllDiagnosesAsync();
        Task<DiagnosisDTO> GetDiagnosisByIdAsync(long id);
        Task<IEnumerable<DiagnosisDTO>> GetDiagnosesByPatientIdAsync(long patientId); // Get by PatientID
        Task<IEnumerable<DiagnosisDTO>> GetDiagnosesByCreatorIdAsync(long creatorId); // Get by CreatorID

         Task<IEnumerable<DiagnosisDTO>> GetDiagnosesByImageIdAsync(long imageId); // Get by ImageID
        Task AddDiagnosisAsync(DiagnosisCreateDTO diagnosisDTO);
        Task UpdateDiagnosisAsync(long id, DiagnosisCreateDTO diagnosisDTO);
        Task DeleteDiagnosisAsync(long id);
        Task<IEnumerable<DiseaseTypeDto>> GetAllDiseaseTypesAsync();
    Task<IEnumerable<DiseaseTypeDto>> SearchDiseaseTypeAsync(string query);
    }
}

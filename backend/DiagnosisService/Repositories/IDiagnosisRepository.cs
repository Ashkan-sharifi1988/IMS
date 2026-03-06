using DiagnosisService.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DiagnosisService.Repositories
{
    public interface IDiagnosisRepository
    {
        Task<IEnumerable<Diagnosis>> GetAllDiagnosesAsync();
        Task<Diagnosis> GetDiagnosisByIdAsync(long id);
        Task<IEnumerable<Diagnosis>> GetDiagnosesByPatientIdAsync(long patientId); // Get by PatientID
        Task<IEnumerable<Diagnosis>> GetDiagnosesByCreatorIdAsync(long creatorId); // Get by CreatorID
         Task<IEnumerable<Diagnosis>> GetDiagnosesByImageIdAsync(long imageId);  //Get By ImageID
        Task AddDiagnosisAsync(Diagnosis diagnosis, List<long> diseaseTypeIds);
        Task UpdateDiagnosisAsync(Diagnosis diagnosis, List<long> diseaseTypeIds);
        Task DeleteDiagnosisAsync(long id);
        Task<IEnumerable<DiseaseType>> GetAllDiseaseTypesAsync();
        Task<IEnumerable<DiseaseType>> SearchDiseaseTypeAsync(string query);
    }
}

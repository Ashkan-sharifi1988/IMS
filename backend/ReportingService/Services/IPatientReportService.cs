using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ReportingService.DTOs;

namespace ReportingService.Services
{
public interface IPatientReportService
{
    Task<PatientMedicalReportDTO> GetPatientMedicalReportAsync(long patientId);
}
}
using ReportingService.DTOs;
using ReportingService.Services;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;


namespace ReportingService.Controllers

{
[ApiController]
[Route("api/[controller]")]
public class PatientReportController : ControllerBase
{
    private readonly IPatientReportService _reportService;

    public PatientReportController(IPatientReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("{patientId}")]
    public async Task<ActionResult<PatientMedicalReportDTO>> GetPatientMedicalReport(long patientId)
    {
        try
        {
            var report = await _reportService.GetPatientMedicalReportAsync(patientId);
            return Ok(report);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
}
namespace ReportingService.DTOs
{
public class PatientMedicalReportDTO
{
    public long PatientId { get; set; }
    public string PatientName { get; set; }
    public List<ImageWithDiagnosesDTO> Images { get; set; }
    public decimal TotalCost { get; set; }
}


}
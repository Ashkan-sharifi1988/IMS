namespace ReportingService.DTOs
{

public class ImageWithDiagnosesDTO
{
    public long ImageId { get; set; }
    public string ImageURL { get; set; }
    public string ImageName { get; set; }
    public string Description { get; set; }
    public string ImageTypeName { get; set; }
    public string PatientCode { get; set; }
    public string? RadiologistName { get; set; }
    public string? DoctorName { get; set; }
    public DateTime CreatedAt { get; set; }
    public decimal ImageCost { get; set; }
    public List<DiagnosisInfoDTO> Diagnoses { get; set; }
    public decimal TotalCost { get => ImageCost + Diagnoses.Sum(d => d.Cost); }
}

}

namespace ReportingService.DTOs
{
public class ImageDTO
{
    public long ImageID { get; set; }
    public string ImageName { get; set; }
    public string ImageURL { get; set; }
    public int ImageTypeID { get; set; }
    public string ImageTypeName { get; set; }
    public string Description { get; set; }
    public long PatientID { get; set; }
    public long? RadiologistID { get; set; }
    public long? DoctorID { get; set; }
    public DateTime CreatedAt { get; set; }
    public long CreatedBy { get; set; }
    public decimal Cost { get; set; } // Associated cost

  
  
}
}
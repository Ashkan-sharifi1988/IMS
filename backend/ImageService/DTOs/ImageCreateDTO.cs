namespace ImageService.DTOs
{
   
public class ImageCreateDTO
{
    public string ImageName { get; set; }
   
    public string Description { get; set; }
     
    public int ImageTypeID { get; set; }
    public long PatientID { get; set; }
    public long? RadiologistID { get; set; }
    public long? DoctorID { get; set; }
    public long CreatedBy { get; set; }
    public decimal Cost { get; set; } // Associated cost
    
}
    }
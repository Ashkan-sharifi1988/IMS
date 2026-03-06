using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ImageService.Models
{
    public class Image
    {
        [Key]
        public long ImageID { get; set; }

        [Required]
        public string ImageName { get; set; } // Name of the image file

        public string? Description { get; set; } // Additional description of the image

        [Required]
        public string ImageURL { get; set; } // URL to the image in AWS S3

        [Required]
        public int ImageTypeID { get; set; } // Reference to Image Type
        [ForeignKey("ImageTypeID")]
        public ImageType ImageType { get; set; }

        [Required]
        public long PatientID { get; set; } // ID of the patient (soft reference to User Service)
   
        public long? RadiologistID { get; set; } // ID of the radiologist (soft reference to User Service)

        public long?  DoctorID { get; set; } // ID of the doctor (soft reference to User Service)
      
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // Timestamp

        [Required]
        public long  CreatedBy { get; set; } // UserID

        [Column(TypeName = "decimal(18,2)")]
        public decimal Cost { get; set; } // Associated cost
    }
}

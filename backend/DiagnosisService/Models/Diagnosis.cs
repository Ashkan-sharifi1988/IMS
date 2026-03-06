using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DiagnosisService.Models
{
    public class Diagnosis
    {
        [Key]
        public long DiagnosisID { get; set; }

        [Required]
        public long ImageID { get; set; } // Foreign Key from ImageService

        [Required]
        public long PatientID { get; set; } // Foreign Key from UserService

        [Required]
        [MaxLength(1000)]
        public string Comment { get; set; } // Feedback or diagnosis provided by the user

        [Required]
        public long CreatorID { get; set; } // User ID of the creator

        [Required]
        [MaxLength(50)]
        public string CreatorRole { get; set; } // Role of the creator (Doctor, Radiologist, etc.)

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // Timestamp for creation

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Cost { get; set; } // Associated cost

        // Many-to-many relationship with DiseaseType
        public ICollection<DiagnosisDiseaseType> DiagnosisDiseaseTypes { get; set; }
    }
}

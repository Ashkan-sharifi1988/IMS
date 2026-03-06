using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DiagnosisService.Models
{
    public class DiseaseType
    {
        [Key]
        public long DiseaseTypeID { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } // Disease type name

        // Many-to-many relationship with Diagnosis
        public ICollection<DiagnosisDiseaseType> DiagnosisDiseaseTypes { get; set; }
    }
}

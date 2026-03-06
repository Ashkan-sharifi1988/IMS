using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DiagnosisService.Models
{
    public class DiagnosisDiseaseType
    {
        [Key]
        public long DiagnosisDiseaseTypeID { get; set; }

        [Required]
        public long DiagnosisID { get; set; }

        [ForeignKey("DiagnosisID")]
        public Diagnosis Diagnosis { get; set; }

        [Required]
        public long DiseaseTypeID { get; set; }

        [ForeignKey("DiseaseTypeID")]
        public DiseaseType DiseaseType { get; set; }
    }
}

namespace ReportingService.DTOs
{
    public class DiagnosisDTO
    {
        public long DiagnosisID { get; set; }
        public long ImageID { get; set; }
        public long PatientID { get; set; }
        public string Comment { get; set; }
        public long CreatorID { get; set; }
        public string CreatorRole { get; set; } // Role of the creator (e.g., Doctor, Radiologist)
        public DateTime CreatedAt { get; set; } // Timestamp for creation
        public List<string> DiseaseTypeNames { get; set; } // List of disease type names
        public decimal Cost { get; set; }
    }
}

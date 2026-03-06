namespace ReportingService.DTOs
{
    public class DiagnosisInfoDTO
    {
        public long DiagnosisID { get; set; }
        public long ImageID { get; set; }
        public long PatientID { get; set; }
        public string Comment { get; set; }
        public string CreatorName { get; set; }
        public string CreatorRole { get; set; } // Role of the creator (e.g., Doctor, Radiologist)
        public DateTime CreatedAt { get; set; } // Timestamp for creation
        public List<string> DiseaseTypes { get; set; }
        public decimal Cost { get; set; }
    }
}

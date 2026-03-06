namespace DiagnosisService.DTOs
{
    public class DiagnosisCreateDTO
    {
        public long ImageID { get; set; }
        public long PatientID { get; set; }
        public string Comment { get; set; } // Mandatory for diagnosis
        public long CreatorID { get; set; }
        public string CreatorRole { get; set; } // Role of the creator
        public List<long> DiseaseTypeIDs { get; set; } // List of disease type references
        public decimal Cost { get; set; } // Cost associated with the diagnosis
    }
}

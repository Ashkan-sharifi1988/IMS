using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using ReportingService.DTOs;

namespace ReportingService.Services
{
   public class PatientReportService : IPatientReportService
{
    private readonly HttpClient _httpClient;
    private readonly string _userServiceUrl;
    private readonly string _imageServiceUrl;
    private readonly string _diagnosisServiceUrl;

    public PatientReportService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _userServiceUrl = configuration["ServiceUrls:UserService"];
        _imageServiceUrl = configuration["ServiceUrls:ImageService"];
        _diagnosisServiceUrl = configuration["ServiceUrls:DiagnosisService"];
    }

    public async Task<PatientMedicalReportDTO> GetPatientMedicalReportAsync(long patientId)
    {
        try
        {
            // Get patient details - direct call to User service
            var patientResponse = await _httpClient.GetAsync($"{_userServiceUrl}/api/user/{patientId}");
            patientResponse.EnsureSuccessStatusCode(); // This will throw if the response is not successful
            var patient = await patientResponse.Content.ReadFromJsonAsync<UserDTO>();

            if (patient == null)
                throw new KeyNotFoundException($"Patient with ID {patientId} not found");

            // Get patient's images - direct call to Image service
            var imagesResponse = await _httpClient.GetAsync($"{_imageServiceUrl}/api/image/by-patient/{patientId}");
            imagesResponse.EnsureSuccessStatusCode();
            var images = await imagesResponse.Content.ReadFromJsonAsync<List<ImageDTO>>();

            var report = new PatientMedicalReportDTO
            {
                PatientId = patientId,
                PatientName = FormatUserName(patient),
                Images = new List<ImageWithDiagnosesDTO>()
            };

            foreach (var image in images)
            {
                UserDTO? radiologistUser = null;
                UserDTO? doctorUser = null;

                if (image.RadiologistID.HasValue)
                {
                    var radiologistResponse = await _httpClient.GetAsync($"{_userServiceUrl}/api/user/{image.RadiologistID}");
                    if (radiologistResponse.IsSuccessStatusCode)
                    {
                        radiologistUser = await radiologistResponse.Content.ReadFromJsonAsync<UserDTO>();
                    }
                }

                if (image.DoctorID.HasValue)
                {
                    var doctorResponse = await _httpClient.GetAsync($"{_userServiceUrl}/api/user/{image.DoctorID}");
                    if (doctorResponse.IsSuccessStatusCode)
                    {
                        doctorUser = await doctorResponse.Content.ReadFromJsonAsync<UserDTO>();
                    }
                }

                // Get diagnoses - direct call to Diagnosis service
                var diagnosesResponse = await _httpClient.GetAsync($"{_diagnosisServiceUrl}/api/diagnosis/by-image/{image.ImageID}");
                List<DiagnosisDTO> diagnoses = new List<DiagnosisDTO>();
                if (diagnosesResponse.IsSuccessStatusCode)
                {
                    diagnoses = await diagnosesResponse.Content.ReadFromJsonAsync<List<DiagnosisDTO>>();
                }

                var imageWithDiagnoses = new ImageWithDiagnosesDTO
                {
                    ImageId = image.ImageID,
                    ImageURL = image.ImageURL,
                    ImageName = image.ImageName,
                    Description = image.Description,
                    ImageTypeName = image.ImageTypeName,
                    PatientCode = patient.UserCode,
                    RadiologistName = radiologistUser != null ? FormatUserName(radiologistUser) : null,
                    DoctorName = doctorUser != null ? FormatUserName(doctorUser) : null,
                    CreatedAt = image.CreatedAt,
                    ImageCost = image.Cost,
                    Diagnoses = new List<DiagnosisInfoDTO>()
                };

                foreach (var diagnosis in diagnoses)
                {
                    var creatorResponse = await _httpClient.GetAsync($"{_userServiceUrl}/api/user/{diagnosis.CreatorID}");
                    UserDTO creator = null;
                    if (creatorResponse.IsSuccessStatusCode)
                    {
                        creator = await creatorResponse.Content.ReadFromJsonAsync<UserDTO>();
                    }

                    imageWithDiagnoses.Diagnoses.Add(new DiagnosisInfoDTO
                    {
                        DiagnosisID = diagnosis.DiagnosisID,
                        Comment = diagnosis.Comment,
                        CreatorRole = diagnosis.CreatorRole,
                        CreatorName = creator != null ? FormatUserName(creator) : "Unknown",
                        CreatedAt = diagnosis.CreatedAt,
                        DiseaseTypes = diagnosis.DiseaseTypeNames,
                        Cost = diagnosis.Cost
                    });
                }

                report.Images.Add(imageWithDiagnoses);
            }

            report.TotalCost = report.Images.Sum(i => i.TotalCost);
            return report;
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"Error communicating with services: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error generating patient medical report: {ex.Message}", ex);
        }
    }

    private string FormatUserName(UserDTO user)
    {
        string fullName = string.Empty;
        if (!string.IsNullOrEmpty(user.FirstName) || !string.IsNullOrEmpty(user.LastName))
        {
            fullName = $" ({user.FirstName} {user.LastName}".Trim() + ")";
        }
        return $"{user.Username}{fullName}";
    }
}
}
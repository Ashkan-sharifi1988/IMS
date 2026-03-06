using System.IO;
using System.Threading.Tasks;

 public interface IFileService
    {
        Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType = "image/jpeg");
        Task DeleteFileAsync(string fileUrl);
        string GetFileNameFromUrl(string fileUrl);
    }
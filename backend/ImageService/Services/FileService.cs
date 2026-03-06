using Amazon.S3;
using Amazon.S3.Transfer;
using System;
using System.IO;
using System.Web;
using System.Threading.Tasks;

namespace ImageService.Services
{
    public class AwsS3FileService : IFileService
    {
        private readonly IAmazonS3 _s3Client;
        private readonly string _bucketName;

        public AwsS3FileService(IAmazonS3 s3Client, string bucketName)
        {
            _s3Client = s3Client;
            _bucketName = bucketName;
        }

        public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType = "image/jpeg")
        {
            try
            {
                // Keep original filename but replace problematic characters
                string sanitizedFileName = SanitizeFileName(fileName);
                
                // Create the raw object key (without encoding)
                string objectKey = $"Images/{sanitizedFileName}";
                
                var uploadRequest = new TransferUtilityUploadRequest
                {
                    InputStream = fileStream,
                    Key = objectKey, // Use unencoded key for S3
                    BucketName = _bucketName,
                    ContentType = contentType,
                   
                };

                var transferUtility = new TransferUtility(_s3Client);
                await transferUtility.UploadAsync(uploadRequest);

                // Return the URL with single encoding for storage in database
                return GenerateS3Url(objectKey);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error uploading file {fileName} to S3", ex);
            }
        }

        public async Task DeleteFileAsync(string fileUrl)
        {
            try
            {
                // Extract the object key from the URL and decode it once
                string objectKey = ExtractObjectKeyFromUrl(fileUrl);
                await _s3Client.DeleteObjectAsync(_bucketName, objectKey);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting file {fileUrl} from S3", ex);
            }
        }

        private string SanitizeFileName(string fileName)
        {
            // Replace invalid characters but keep spaces
            var invalidChars = Path.GetInvalidFileNameChars();
            foreach (char invalidChar in invalidChars)
            {
                fileName = fileName.Replace(invalidChar, '_');
            }
            return fileName;
        }

        private string GenerateS3Url(string objectKey)
        {
            // Single encode the object key for the URL
            string encodedKey = HttpUtility.UrlEncode(objectKey).Replace("+", "%20");
            return $"https://{_bucketName}.s3.{_s3Client.Config.RegionEndpoint.SystemName}.amazonaws.com/{encodedKey}";
        }

        private string ExtractObjectKeyFromUrl(string fileUrl)
        {
            var baseUrl = $"https://{_bucketName}.s3.{_s3Client.Config.RegionEndpoint.SystemName}.amazonaws.com/";
            string encodedKey = fileUrl.Replace(baseUrl, "");
            // Decode once to get back to the original object key
            return HttpUtility.UrlDecode(encodedKey);
        }

        public string GetFileNameFromUrl(string fileUrl)
        {
            return ExtractObjectKeyFromUrl(fileUrl);
        }
    }
}
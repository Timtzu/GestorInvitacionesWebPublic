using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Drive.v3.Data;
using Google.Apis.Services;
using SixLabors.ImageSharp;

namespace InvitacionesWeb.GoogleService
{
    public class GoogleDriveService : IGoogleDriveService
    {
        private readonly DriveService _driveService;
        public GoogleDriveService()
        {
            var credential = GoogleCredential.FromFile("secure-folder/service-account.json")
                .CreateScoped(DriveService.Scope.Drive);
            _driveService = new DriveService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "InvitacionesWeb",
                 
            });
        }
        public async Task<string> UploadImageToDrive(Stream imageStream, string folderId, string fileName, string contentType)
        {
         ;
            var fileMetadata = new Google.Apis.Drive.v3.Data.File()
            {
                Name = fileName,
                Parents = new List<string> { folderId }
            };
            var request = _driveService.Files.Create(fileMetadata, imageStream, contentType);
            Console.WriteLine(request.ResponseBody);
            request.Fields = "id";
            await request.UploadAsync();
           
            var fileId = request.ResponseBody.Id;
            // Set permissions to anyone with link can view
            var permission = new Permission { Type = "anyone", Role = "reader" };
            await _driveService.Permissions.Create(permission, fileId).ExecuteAsync();
            return fileId;
        }
        public async Task ListFolders()
        {
            var request = _driveService.Files.List();
            request.Q = "mimeType='application/vnd.google-apps.folder'";
            var response = await request.ExecuteAsync();
            foreach (var file in response.Files)
            {
                Console.WriteLine($"Folder: {file.Name}, ID: {file.Id}");
            }
        }
        public async Task DeleteImageFromDrive(string fileId)
        {
            Console.WriteLine(fileId);
            if (string.IsNullOrEmpty(fileId))
            {
                throw new ArgumentException("File ID cannot be null or empty.", nameof(fileId));
            }
            try
            {
                var request = _driveService.Files.Delete(fileId);
                await request.ExecuteAsync();
                Console.WriteLine($"File with ID {fileId} deleted successfully.");
            }
            
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while deleting file with ID {fileId}: {ex.Message}", ex);
            }
        }
    }
    public interface IGoogleDriveService
    {
        Task<string> UploadImageToDrive(Stream imageStream, string folderId, string fileName, string contentType);
        Task ListFolders();
        Task DeleteImageFromDrive(string fileId);
    }
}

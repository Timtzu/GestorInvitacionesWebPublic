using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Drive.v3.Data;
using Google.Apis.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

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
            try
            {
                var fileMetadata = new Google.Apis.Drive.v3.Data.File()
                {
                    Name = fileName,
                    Parents = new List<string> { folderId }
                };

                var request = _driveService.Files.Create(fileMetadata, imageStream, contentType);
                request.SupportsAllDrives = true; // Soporte para unidades compartidas
                request.Fields = "id, name";

                var uploadResult = await request.UploadAsync();

                // Verificar errores de subida
                if (uploadResult.Exception != null)
                {
                    throw new Exception($"Fallo al subir: {uploadResult.Exception.Message}", uploadResult.Exception);
                }

                // Verificar si se obtuvo el ID del archivo
                if (request.ResponseBody?.Id != null)
                {
                    var fileId = request.ResponseBody.Id;
                    // Establecer permisos para "cualquiera con el enlace puede ver"
                    /*var permission = new Permission { Type = "anyone", Role = "reader" };
                    var permissionRequest = _driveService.Permissions.Create(permission, fileId);
                    permissionRequest.SupportsAllDrives = true; // Asegurar soporte para unidades compartidas
                    await permissionRequest.ExecuteAsync();*/
                    return fileId;
                }
                else
                {
                    // Solución alternativa: listar archivos en la carpeta
                    var listRequest = _driveService.Files.List();
                    listRequest.Q = $"'{folderId}' in parents and name = '{fileName}' and trashed = false";
                    listRequest.Spaces = "drive";
                    listRequest.SupportsAllDrives = true;
                    listRequest.Fields = "files(id, name)";
                    var response = await listRequest.ExecuteAsync();

                    var uploadedFile = response.Files.FirstOrDefault(f => f.Name == fileName);
                    if (uploadedFile != null)
                    {
                        var fileId = uploadedFile.Id;
                        /*var permission = new Permission { Type = "anyone", Role = "reader" };
                        var permissionRequest = _driveService.Permissions.Create(permission, fileId);
                        permissionRequest.SupportsAllDrives = true; // Asegurar soporte para unidades compartidas
                        await permissionRequest.ExecuteAsync();*/
                        return fileId;
                    }
                    else
                    {
                        throw new Exception($"Archivo '{fileName}' no encontrado en la unidad compartida tras la subida.");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al subir la imagen a Google Drive", ex);
            }
        }

        public async Task ListFolders()
        {
            try
            {
                // Modified to list shared drives
                var request = _driveService.Files.List();
                request.Q = "mimeType='application/vnd.google-apps.folder'";
                request.Spaces = "drive";
                request.SupportsAllDrives = true;
                request.Fields = "files(id, name)";
                var response = await request.ExecuteAsync();

                foreach (var file in response.Files)
                {
                    Console.WriteLine($"Folder: {file.Name}, ID: {file.Id}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error listing folders: {ex.Message}");
            }
        }

        public async Task DeleteImageFromDrive(string fileId)
        {
            if (string.IsNullOrEmpty(fileId))
            {
                throw new ArgumentException("File ID cannot be null or empty.", nameof(fileId));
            }

            try
            {
                var request = _driveService.Files.Delete(fileId);
                request.SupportsAllDrives = true; // Enable shared drive support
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
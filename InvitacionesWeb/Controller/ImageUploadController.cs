using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Threading.Tasks;
using Google.Apis.Drive.v3;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using InvitacionesWeb.GoogleService;
using Microsoft.AspNetCore.Authorization;
using InvitacionesWeb.Utils;

namespace InvitacionesWeb.Controller
{

    [ApiController]
    [Route("api/imageupload")]
    [Authorize(Policy = "AllUsers")]
    public class ImageUploadController : ControllerBase
    {
        private readonly IGoogleDriveService _driveService;
        public ImageUploadController(IGoogleDriveService driveService)
        {
            _driveService = driveService;
        }

        [HttpPost("empleado")]
        public async Task<IActionResult> UploadEmpleadoImage(IFormFile image)
        {
            return await UploadImage(image, "1Eof2leClQiTKAq8CXETRK19LjyZ8dqaK"); // Replace with your actual Empleados folder ID
        }

        [HttpPost("invitacion")]
        public async Task<IActionResult> UploadInvitacionImage(IFormFile image)
        {
            return await UploadImage(image, "1HZNwdV4OYvZGqR4mbELC1aJdAu74GKix"); // Replace with your actual Clientes folder ID
        }
       
        [HttpDelete("eliminarArchivo/{idFile}")]
        public async Task<IActionResult> EliminarImagen(string? idFile)
        {
            if (string.IsNullOrEmpty(idFile))
            {
                return BadRequest(new { message = "Image ID cannot be null or empty." });
            }
            try
            {
                await _driveService.DeleteImageFromDrive(idFile);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"An unexpected error occurred while deleting image: {ex.Message}" });
            }
        }
        public class ScreenshotRequest
        {
            public string? Url { get; set; }
        }

        [HttpPost("screenshot/invitacion")]
        public async Task<IActionResult> TakeScreenShotInvitacion([FromBody] ScreenshotRequest request)
        {
            return await UploadScreenshot(request.Url, "1HZNwdV4OYvZGqR4mbELC1aJdAu74GKix");
        }
        [HttpPost("screenshot")] // Nuevo endpoint para subir screenshots
    public async Task<IActionResult> UploadScreenshot(string url, string folderId)
    {
        var capturador = new CapturadorSitios();
        await capturador.TakeScreenShotAndRetrieveStream(url);

        if (capturador.ScreenshotStream == null)
            return BadRequest("Failed to capture screenshot.");
        

        // Crear un IFormFile "fake" a partir del MemoryStream
        var fileName = $"{url}.jpg"; // o .png, dependiendo del formato que uses
        var contentType = "image/jpeg";   // o image/png
        var formFile = new FormFile(
            baseStream: capturador.ScreenshotStream,
            baseStreamOffset: 0,
            length: capturador.ScreenshotStream.Length,
            name: "screenshot",
            fileName: fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = contentType
        };

        return await UploadImage(formFile, folderId);
    }
        private async Task<IActionResult> UploadImage(IFormFile image, string folderId)
        {
            // Check if an image was provided
            if (image == null || image.Length == 0)
                return BadRequest("No image provided.");

            // Validate image type and size
            if (!IsValidImage(image))
                return BadRequest("Invalid image file. Only JPEG and PNG are allowed, and size must be under 5MB.");

            // Optimize the image
            using var memoryStream = new MemoryStream();
            await image.CopyToAsync(memoryStream);
            memoryStream.Position = 0;

            using var optimizedImage = await OptimizeImageAsync(memoryStream);
            // Upload to Google Drive
            var fileId = await _driveService.UploadImageToDrive(optimizedImage, folderId, image.FileName, image.ContentType);

            return Ok(fileId);
        }

        private bool IsValidImage(IFormFile file)
        {
            var allowedTypes = new[] { "image/jpeg", "image/png", "image/jpg"};
            return allowedTypes.Contains(file.ContentType) && file.Length <= 5 * 1024 * 1024; // 5MB limit
        }

        private async Task<Stream> OptimizeImageAsync(Stream imageStream)
        {
            using var image = await Image.LoadAsync(imageStream);
            if (image.Width > 1024)
            {
                image.Mutate(x => x.Resize(1024, 0)); // Resize to max width 1024px, maintain aspect ratio
            }
            var outputStream = new MemoryStream();
            await image.SaveAsync(outputStream, image.Metadata.DecodedImageFormat);
            outputStream.Position = 0;
            return outputStream;
        }
    }


}

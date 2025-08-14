using ScreenshotOne;
using System.IO;
using Microsoft.AspNetCore.Http; // Necesario para IFormFile

namespace InvitacionesWeb.Utils;
public class CapturadorSitios
{
    private string? screenshotUrl = "screenshot";
    private MemoryStream? screenshotStream; // Cambiado a MemoryStream

    public string? ScreenshotUrl => screenshotUrl;
    public MemoryStream? ScreenshotStream => screenshotStream; // Propiedad para acceder al stream

    public async Task TakeScreenShotAndRetrieveStream(string url)
    {
        try
        {
            //entra a https://screenshotone.com/ y genera tus llaves
            var accessKey = "aqui va la llave de acceso";
            var secretKey = "Llave Secreta";

           

            var client = new ScreenshotOne.Client(accessKey, secretKey);
            var options = TakeOptions.Url(url)
                .FullPage(false)
                .ViewportWidth(500)
                .ViewportHeight(500)
                .Format(Format.WEBP)
                .BlockCookieBanners(true);

            // 1. Generar la URL (opcional)
            screenshotUrl = client.GenerateTakeUrl(options);
         
            // 2. Recuperar la imagen directamente como un array de bytes
            byte[] screenshotBytes = await client.Take(options);

            // 3. Crear un MemoryStream a partir de los bytes
            screenshotStream = new MemoryStream(screenshotBytes);
            screenshotStream.Position = 0; // Importante: resetear la posición del stream al inicio

        }
       
        catch (Exception ex)
        {
            Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            screenshotUrl = null;
            screenshotStream = null;
        }
    }
}
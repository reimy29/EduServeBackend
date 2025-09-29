using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("api/images")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        [Authorize(Roles = "ADM, SADM, DOC, EST")]
        [HttpGet("perfil/{fileName}")]
        public IActionResult GetProfileImage(string fileName)
        {
            var imagePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot", "images", "perfil", fileName);

            if (!System.IO.File.Exists(imagePath))
                return NotFound();

            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            string contentType = extension switch
            {
                ".png" => "image/png",
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                _ => "application/octet-stream"
            };

            return PhysicalFile(imagePath, contentType);
        }
    }
}

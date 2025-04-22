using EduServer_Plataform.Application.Services.Command.Persona;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Persona;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Command.persona
{
    public class UpdateFotoPerfilHandler : IRequestHandler<UpdateFotoPerfil, bool>
    {
        private readonly IPersona _personaRepository;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<UpdateFotoPerfilHandler> _logger;

        public UpdateFotoPerfilHandler(IPersona personaRepository, IWebHostEnvironment env, ILogger<UpdateFotoPerfilHandler> logger)
        {
            _personaRepository = personaRepository;
            _env = env;
            _logger = logger;
        }
        public async Task<bool> Handle(UpdateFotoPerfil request, CancellationToken cancellationToken)
        {
            if (request.Foto == null || request.Foto.Length == 0)
            {
                _logger.LogWarning("Intento de actualización de foto sin archivo adjunto");
                return false;
            }

            try
            {
                // Obtener la persona
                var persona = await _personaRepository.GetByIdAsync(request.IdPersona);
                if (persona == null)
                {
                    _logger.LogWarning($"No se encontró persona con ID: {request.IdPersona}");
                    return false;
                }

                // Determinar la ruta base
                var basePath = _env.WebRootPath;
                if (string.IsNullOrEmpty(basePath))
                {
                    basePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

                    if (!Directory.Exists(basePath))
                    {
                        try
                        {
                            Directory.CreateDirectory(basePath);
                            _logger.LogInformation($"Se creó el directorio wwwroot en: {basePath}");
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "No se pudo crear el directorio wwwroot. Usando ruta temporal.");
                            basePath = Path.GetTempPath();
                        }
                    }
                }

                // Eliminar la imagen anterior si existe
                if (!string.IsNullOrEmpty(persona.Imagen))
                {
                    try
                    {
                        var oldFilePath = Path.Combine(basePath, persona.Imagen.TrimStart('/'));
                        if (File.Exists(oldFilePath))
                        {
                            File.Delete(oldFilePath);
                            _logger.LogInformation($"Imagen anterior eliminada: {oldFilePath}");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error al eliminar la imagen anterior");
                        // Continuar aunque falle la eliminación
                    }
                }

                // Crear directorio para imágenes de perfil
                var uploadsFolder = Path.Combine(basePath, "images", "perfil");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                    _logger.LogInformation($"Directorio de imágenes creado: {uploadsFolder}");
                }

                // Validar extensión del archivo
                var fileExtension = Path.GetExtension(request.Foto.FileName).ToLower();
                if (fileExtension != ".jpg" && fileExtension != ".jpeg" && fileExtension != ".png")
                {
                    _logger.LogWarning($"Extensión de archivo no permitida: {fileExtension}");
                    return false;
                }

                // Generar nombre único para el archivo
                var fileName = $"{Guid.NewGuid()}{fileExtension}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                // Guardar el archivo
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await request.Foto.CopyToAsync(stream, cancellationToken);
                    _logger.LogInformation($"Imagen guardada en: {filePath}");
                }

                // Actualizar solo la imagen en la base de datos
                var imagePath = $"images/perfil/{fileName}";
                var updateResult = await _personaRepository.UpdateAsync(request.IdPersona, imagePath);

                if (!updateResult)
                {
                    _logger.LogError("No se pudo actualizar la imagen en la base de datos");
                }

                return updateResult;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar la foto de perfil");
                throw;
            }
        }
        /*public async Task<bool> Handle(UpdateFotoPerfil request, CancellationToken cancellationToken)
        {
            // Obtener la persona (ahora devuelve PersonaDTO)
            var persona = await _personaRepository.GetByIdAsync(request.IdPersona);
            if (persona == null) return false;

            if (request.Foto != null && request.Foto.Length > 0)
            {
                // Eliminar la imagen anterior si existe
                if (!string.IsNullOrEmpty(persona.Imagen))
                {
                    var oldFilePath = Path.Combine(_env.WebRootPath, persona.Imagen.TrimStart('/'));
                    if (File.Exists(oldFilePath))
                    {
                        File.Delete(oldFilePath);
                    }
                }

                // Crear directorio si no existe
                var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "perfil");
                Directory.CreateDirectory(uploadsFolder);

                // Generar nombre único para el archivo
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(request.Foto.FileName)}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                // Guardar el archivo
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await request.Foto.CopyToAsync(stream, cancellationToken);
                }

                // Actualizar solo la imagen en la base de datos
                var imagePath = $"images/perfil/{fileName}";
                return await _personaRepository.UpdateAsync(request.IdPersona, imagePath);
            }

            return false;
        }*/
    }
}

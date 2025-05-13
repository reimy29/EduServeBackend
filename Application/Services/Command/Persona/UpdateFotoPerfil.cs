using MediatR;
using EduServer_Plataform.Domain.common.Validations;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.Persona
{
    public class UpdateFotoPerfil : IRequest<bool>
    {
        public Guid IdPersona { get; set; }
        [AllowedExtensions(new string[] { ".jpg", ".png", ".jpeg" })]
        [MaxFileSize(5 * 1024 * 1024)] // 5MB
        public IFormFile Foto { get; set; }

    }
}

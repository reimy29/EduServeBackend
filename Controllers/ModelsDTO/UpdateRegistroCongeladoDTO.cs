using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class UpdateRegistroCongeladoDTO
    {
        public bool EstaCongelado { get; set; }
        public string? TipoCongelacion { get; set; }
    }
}

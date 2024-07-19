using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Registro
{
    public class CreateRegistro : IRequest<RegistroDTO>
    {
        public DateTime FechaRegistro { get; set; }
        public string? Estado { get; set; }
        public float? NotaFinal { get; set; }
        public float? TotalPrecio { get; set; }
        public Guid IdGrupo { get; set; }
        public Guid IdEstudiante { get; set; }
    }
}

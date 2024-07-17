using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Programa
{
    public class UpdatePrograma : IRequest<ProgramaDTO>
    {
        public Guid IdPrograma { get; set; }
        public string Nombre { get; set; }
        public string Duracion { get; set; }
        public string TotalPrecio { get; set; }
    }
}

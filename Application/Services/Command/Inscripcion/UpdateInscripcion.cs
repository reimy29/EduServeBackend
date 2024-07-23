using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Inscripcion
{
    public class UpdateInscripcion : IRequest<InscripcionDTO>
    { 
        public Guid IdInscripcion { get; set; } 
        public string? Descripcion { get; set; }
        public Guid? IdPrograma { get; set; }
        public Guid? IdEstudiante { get; set; }
        public Guid? IdCursoExtra { get; set; }
    }
}

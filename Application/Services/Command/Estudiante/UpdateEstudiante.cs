using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Estudiante
{
    public class UpdateEstudiante:IRequest<int>
    {
        public string CodEstudiante { get; set; }
        public Guid? IdPersona { get; set; }
        public Guid? IdPrograma { get; set; }
    }
}

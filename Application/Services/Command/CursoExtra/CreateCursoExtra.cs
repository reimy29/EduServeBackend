using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.CursoExtra
{
    public class CreateCursoExtra : IRequest<CursoExtraDTO>
    {
        public string Nombre { get; set; }
        public DateTime HoraInicio { get; set; }
        public DateTime HoraFin { get; set; }
    }
}

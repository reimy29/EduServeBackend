using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.CursoExtra
{
    public class UpdateCursoExtra : IRequest<CursoExtraDTO>
    {
        public Guid IdCursoExtra { get; set; }
        public string Nombre { get; set; }
        public TimeSpan? HoraInicio { get; set; }
        public TimeSpan? HoraFin { get;set; }
    }
}

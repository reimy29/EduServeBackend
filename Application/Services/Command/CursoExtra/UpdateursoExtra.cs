using MediatR;

namespace EduServer_Plataform.Application.Services.Command.CursoExtra
{
    public class UpdateCursoExtra : IRequest<int>
    {
        public Guid IdCursoExtra { get; set; }
        public string Nombre { get; set; }
        public DateTime? HoraInicio { get; set; }
        public DateTime? HoraFin { get; set; }
    }
}

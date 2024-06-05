using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Asistencia
{
    public class CreateAsistencia : IRequest<int>
    {
        public Guid? IdMateria { get; set; }
        public Guid? IdTipo { get; set; }
        public string CodDocente { get; set; }
        public string CodEstudiante { get; set; }
        public DateTime FechaAsistencia { get; set; }
    }
}

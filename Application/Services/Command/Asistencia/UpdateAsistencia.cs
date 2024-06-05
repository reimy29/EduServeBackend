using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Asistencia
{
    public class UpdateAsistencia:IRequest<int>
    {
        public Guid IdAsistencia { get; set; }
        public Guid? IdMateria { get; set; }
        public Guid? IdTipo { get; set; }
        public string CodDocente { get; set; }
        public string CodEstudiante { get; set; }
    }
}

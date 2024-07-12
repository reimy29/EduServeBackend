using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Inscripcion
{
    public class CreateInscripcion : IRequest<Guid>
    {
        public string? Descripcion { get; set; }
        public Guid? IdPrograma { get; set; }
        public Guid IdEstudiante { get; set; }
        public Guid? IdCursoExtra { get; set; }
    }
}

using MediatR;

namespace EduServer_Plataform.Application.Services.Command.EstudianteMateria
{
    public class CreateRegistro : IRequest<int>
    {
        public Guid? IdMateria { get; set; }
        public DateTime? FechaInscrito { get; set; }
        public string? CodEstudiante { get; set; }
        public string? Descripcion { get; set; }
        public bool? Inscrito { get; set; }
        public int? Nota { get; set; }
    }
}

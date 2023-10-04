using MediatR;

namespace EduServer_Plataform.Application.Services.Command.DocenteMateria
{
    public class UpdateDocenteMateria:IRequest<int>
    {
        public Guid IdRegDocenteMateria { get; set; }
        public string? CodDocente { get; set; }
        public Guid? IdFecha { get; set; }
        public Guid? IdMateria { get; set; }
    }
}

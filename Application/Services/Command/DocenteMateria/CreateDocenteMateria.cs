using MediatR;

namespace EduServer_Plataform.Application.Services.Command.DocenteMateria
{
    public class CreateDocenteMateria:IRequest<int>
    {
        public string CodDocente { get; set; }
        public Guid IdFecha { get; set; }
        public Guid IdMateria { get; set; }
    }
}

using MediatR;

namespace EduServer_Plataform.Application.Services.Command.DocenteMateria
{
    public class DeleteDocenteMateria:IRequest<Unit>
    {
        public long IdRegDocenteMateria { get; set; }
    }
}

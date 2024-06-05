using MediatR;

namespace EduServer_Plataform.Application.Services.Command.DocenteMateria
{
    public class DeleteDocenteMateria : IRequest<int>
    {
        public Guid IdDocenteMateria { get; set; }
    }
}

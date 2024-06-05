using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Materia
{
    public class DeleteMateria : IRequest<int>
    {
        public int MateriaId { get; set; }
    }
}

using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Materia
{
    public class UpdateMateria:IRequest<Unit>
    {
        public int MateriaId { get; set; }
        public string? Codigo { get; set; }
        public string? Nombre { get; set; }
    }
}

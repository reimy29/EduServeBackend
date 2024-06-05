using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Materia
{
    public class CreateMateria : IRequest<long>
    {
        public string codigo { get; set; }
        public string nombre { get; set; }
        public Guid IdModulo { get; set; }
    }
}

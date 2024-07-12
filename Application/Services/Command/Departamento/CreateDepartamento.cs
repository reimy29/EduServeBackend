using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Departamento
{
    public class CreateDepartamento : IRequest<Guid>
    {
        public string NombreDepartamento { get; set; }
        public Guid? IdPais { get; set; }
    }
}

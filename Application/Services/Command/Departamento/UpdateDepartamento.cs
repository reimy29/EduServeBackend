using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Departamento
{
    public class UpdateDepartamento : IRequest<int>
    {
        public long IdDepartamento { get; set; }
        public string? Nombre { get; set;}
        public string? NombreDepartamento { get; set;}
    }
}

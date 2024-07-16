using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Departamento
{
    public class UpdateDepartamento : IRequest<DepartamentoDTO>
    {
        public Guid IdDepartamento { get; set; }
        public string? Nombre { get; set;}
        public Guid? IdPais { get; set;}
    }
}

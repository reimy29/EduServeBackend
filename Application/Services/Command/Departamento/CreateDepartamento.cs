using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Departamento
{
    public class CreateDepartamento : IRequest<DepartamentoDTO>
    {
        public string Nombre { get; set; }
        public Guid IdPais { get; set; }
    }
}

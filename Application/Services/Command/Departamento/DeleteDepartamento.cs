using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Departamento
{
    public class DeleteDepartamento : IRequest<int>
    {
        public Guid IdDepartamento { get; set; }
    }
}

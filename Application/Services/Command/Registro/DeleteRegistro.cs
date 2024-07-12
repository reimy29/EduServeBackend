using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Registro
{
    public class DeleteRegistro : IRequest<int>
    {
        public Guid IdRegistro { get; set; }
    }
}

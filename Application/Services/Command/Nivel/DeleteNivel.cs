using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Nivel
{
    public class DeleteNivel : IRequest<int>
    {
        public Guid IdNivel { get; set; }
    }
}

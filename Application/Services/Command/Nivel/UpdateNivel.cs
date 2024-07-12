using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Nivel
{
    public class UpdateNivel : IRequest<int>
    {
        public Guid IdNivel { get; set; }
        public string Nombre { get; set; }
    }
}

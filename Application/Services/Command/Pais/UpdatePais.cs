using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Pais
{
    public class UpdatePais : IRequest<PaisDTO>
    {
        public Guid IdPais { get; set; }
        public string? Nombre { get; set; }

    }
}

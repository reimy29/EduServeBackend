using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Pais
{
    public class CreatePais : IRequest<PaisDTO>
    {
        public string Nombre { get; set; }
    }
}

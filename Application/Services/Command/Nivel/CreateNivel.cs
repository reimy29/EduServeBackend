using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Nivel
{
    public class CreateNivel : IRequest<NivelDTO>
    {
        public string Nombre { get; set; }
        public string Sigla { get; set; }
    }
}

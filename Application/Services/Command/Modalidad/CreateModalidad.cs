using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Modalidad
{
    public class CreateModalidad : IRequest<ModalidadDTO>
    {
        public string Nombre { get; set; }
    }
}

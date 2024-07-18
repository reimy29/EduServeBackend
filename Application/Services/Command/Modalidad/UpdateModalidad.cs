using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Modalidad
{
    public class UpdateModalidad : IRequest<ModalidadDTO>
    {
        public Guid IdModalidad { get; set; }
        public string Nombre { get; set; }
    }
}

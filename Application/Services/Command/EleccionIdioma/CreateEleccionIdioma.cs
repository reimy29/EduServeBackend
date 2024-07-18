using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.EleccionIdioma
{
    public class CreateEleccionIdioma : IRequest<EleccionIdiomaDTO>
    {
        public Guid IdInscripcion { get; set; }
        public Guid IdIdioma { get; set; }
        public Guid IdModulo { get; set; }

    }
}

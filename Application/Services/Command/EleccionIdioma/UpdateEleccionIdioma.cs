using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Command.EleccionIdioma
{
    public class UpdateEleccionIdioma : IRequest<EleccionIdiomaDTO>
    {
        public Guid IdEleccionIdioma { get; set; }
        public Guid? IdInscripcion { get; set; }
        public Guid? IdIdioma { get; set; }
        public Guid? IdModulo { get; set; }
    }
}

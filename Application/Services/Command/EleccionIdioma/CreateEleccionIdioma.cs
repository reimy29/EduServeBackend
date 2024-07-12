using MediatR;

namespace EduServer_Plataform.Application.Services.Command.EleccionIdioma
{
    public class CreateEleccionIdioma : IRequest<Guid>
    {
        public Guid IdInscripcion { get; set; }
        public Guid IdIdioma { get; set; }
        public Guid IdModulo { get; set; }

    }
}

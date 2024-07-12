using MediatR;

namespace EduServer_Plataform.Application.Services.Command.EleccionIdioma
{
    public class DeleteEleccionIdioma : IRequest<int>
    {
        public Guid IdEleccionIdioma { get; set; }
    }
}

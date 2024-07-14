using MediatR;

namespace EduServer_Plataform.Application.Services.Command.OrganizacionSocial
{
    public class CreateOrganizacionSocial : IRequest<Guid>
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
    }
}

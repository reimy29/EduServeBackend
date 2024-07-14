using MediatR;

namespace EduServer_Plataform.Application.Services.Command.OrganizacionSocial
{
    public class DeleteOrganizacionSocial : IRequest<int>
    {
        public Guid IdOrganizacionSocial { get; set; }
    }
}

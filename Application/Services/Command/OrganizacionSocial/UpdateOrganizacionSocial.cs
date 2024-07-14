using MediatR;

namespace EduServer_Plataform.Application.Services.Command.OrganizacionSocial
{
    public class UpdateOrganizacionSocial : IRequest<int>
    {
        public Guid IdOrganizacionSocial { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
    }
}

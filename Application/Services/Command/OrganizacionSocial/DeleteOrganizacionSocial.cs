using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Application.Services.Command.OrganizacionSocial
{
    public class DeleteOrganizacionSocial : IRequest<IActionResult>
    {
        public Guid IdOrganizacionSocial { get; set; }
    }
}

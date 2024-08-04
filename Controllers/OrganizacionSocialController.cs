using EduServer_Plataform.Application.Services.Command.OrganizacionSocial;
using EduServer_Plataform.Application.Services.Queries.OrganizacionSocial;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("organizacionsocial")]
    [ApiController]
    public class OrganizacionSocialController : CustomControllerBase
    {
        [Authorize(Roles = "ADM, SADM")]
        [HttpPost()]
        public async Task<ActionResult<OrganizacionSocialDTO>> CreateOrganizacionSocial(CreateOrganizacionSocial data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<OrganizacionSocial>))]
        public async Task<ActionResult<OrganizacionSocialDTO>> UpdateOrganizacionSocial(Guid id, UpdateOrganizacionSocial data, CancellationToken cancellationToken)
        {
            data.IdOrganizacionSocial = id;
            return await Mediator.Send(data, cancellationToken);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpDelete("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<OrganizacionSocial>))]
        public async Task<IActionResult> DeleteOrganizacionSocial(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteOrganizacionSocial { IdOrganizacionSocial = id }, token);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet()]
        public async Task<ActionResult<List<OrganizacionSocialDTO>>> GetAllOrganizacionSocial(CancellationToken token)
        {
            var organizacionsocials = await Mediator.Send(new GetAllOrganizacionSocial(), token);  // Utiliza la propiedad Mediator
            return Ok(organizacionsocials);
        }
        [Authorize(Roles = "ADM, SADM")]
        [HttpGet("{id}")]
        [ServiceFilter(typeof(ValidarExisteEntidadById<OrganizacionSocial>))]
        public async Task<ActionResult<OrganizacionSocialDTO>> GetOneDepartamentoId(Guid id, CancellationToken cancellationToken)
        {
            return await Mediator.Send(new GetOrganizacionSocialId { IdOrganizacionSocial = id }, cancellationToken);
        }
    }
}

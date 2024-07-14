using EduServer_Plataform.Application.Services.Command.OrganizacionSocial;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [Route("organizacionsocial")]
    [ApiController]
    public class OrganizacionSocialController : CustomControllerBase
    {
        [HttpPost()]
        public async Task<ActionResult<Guid>> CreateOrganizacionSocial(CreateOrganizacionSocial data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpPut()]
        public async Task<ActionResult<int>> UpdateOrganizacionSocial(UpdateOrganizacionSocial data, CancellationToken token)
        {
            return await Mediator.Send(data, token);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<int>> DeleteOrganizacionSocial(Guid id, CancellationToken token)
        {
            return await Mediator.Send(new DeleteOrganizacionSocial { IdOrganizacionSocial = id }, token);
        }
    }
}

using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EduServer_Plataform.Controllers
{
    [ApiController]
    public class CustomControllerBase : ControllerBase
    {
        private IMediator? _mediator;
        protected IMediator Mediator => _mediator ?? (_mediator = HttpContext.RequestServices.GetService<IMediator>());
    }
}

using EduServer_Plataform.Application.Services.Command.Modulo;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Command.modulo
{
    public class UpdateModuloHandler : IRequestHandler<UpdateModulo, int>
    {
        public Task<int> Handle(UpdateModulo request, CancellationToken cancellationToken)
        {

            
            throw new NotImplementedException();
        }
    }
}

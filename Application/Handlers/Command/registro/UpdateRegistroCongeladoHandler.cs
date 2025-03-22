using MediatR;
using EduServer_Plataform.Application.Services.Command.Registro;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Registro;
using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Application.Handlers.Command.registro
{
    public class UpdateRegistroCongeladoHandler : IRequestHandler<UpdateRegistroCongelado, bool>
        {
        private readonly IRegistro _registrorepository;

            public UpdateRegistroCongeladoHandler(IRegistro registroRepository)
            {
                _registrorepository = registroRepository;
            }

            public async Task<bool> Handle(UpdateRegistroCongelado request, CancellationToken cancellationToken)
            {
                if (request.EstaCongelado && !Enum.TryParse<TipoCongelacion>(request.TipoCongelacion, out _))
                {
                    throw new ArgumentException("Tipo de congelación inválido.");
                }
                return await _registrorepository.UpdateRegistroCongelado(
                        request.IdRegistro,
                        request.EstaCongelado,
                        request.TipoCongelacion,
                        cancellationToken
                    );
            }
    }
}

using EduServer_Plataform.Application.Services.Command.Departamento;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Departamento;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.Departamento
{
    public class CreateDepartamentoHandler : IRequestHandler<CreateDepartamento, Guid>
    {
        private readonly IDepartamento _departamentorepository;

        public CreateDepartamentoHandler (IDepartamento departamentorepository ) 
        {
            _departamentorepository = departamentorepository;
        }

        public class ValidaDepartamento : AbstractValidator<CreateDepartamento>
        {
            public ValidaDepartamento()
            {
                RuleFor(x => x.NombreDepartamento).NotEmpty();
            }
        }

        public async Task<Guid> Handle(CreateDepartamento request,  CancellationToken cancellationToken)
        {
            var departamento = new DepartamentoDTO
            {
                NombreDepartamento = request.NombreDepartamento,
                IdPais = request.IdPais
            };

            var resultado = await _departamentorepository.RegisterDepartamento(departamento, cancellationToken);

            if (resultado != Guid.Empty) 
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del departamento, verifique que los datos enviados sean validos" });
        }
    }
}

using EduServer_Plataform.Application.Services.Command.Departamento;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Departamento;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.Departamento
{
    public class CreateDepartamentoHandler : IRequestHandler<CreateDepartamento, DepartamentoDTO>
    {
        private readonly IDepartamento _departamentorepository;
        private readonly eduserverContext _context;

        public CreateDepartamentoHandler (IDepartamento departamentorepository, eduserverContext context ) 
        {
            _departamentorepository = departamentorepository;
            _context = context;
        }

        public class ValidaDepartamento : AbstractValidator<CreateDepartamento>
        {
            public ValidaDepartamento()
            {
                RuleFor(x => x.Nombre)
                   .NotEmpty().WithMessage("Ingrese el nombre, no se puede enviar un campo vacío")
                   .MaximumLength(60).WithMessage("El nombre no puede exceder los 60 caracteres");

                RuleFor(x => x.IdPais)
                    .NotEmpty().WithMessage("Ingrese el pais, no se puede enviar un campo vacío");
            }       
        }
        private async Task<bool> NombreExiste(string nombre, CancellationToken cancellationToken)
        {
            return await _context.Departamento
                .AnyAsync(i => i.Nombre == nombre && i.Habilitado == true, cancellationToken);
        }
        
        public async Task<DepartamentoDTO> Handle(CreateDepartamento request,  CancellationToken cancellationToken)
        {
                if (await NombreExiste(request.Nombre.Trim(), cancellationToken))
                {
                    throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El nombre de departamento ya existe" });
                }

                var departamentoData = new DepartamentoDTO
                {
                    Nombre = request.Nombre.Trim(),
                    IdPais = request.IdPais
                };

                var nuevoDepartamento = await _departamentorepository.RegisterDepartamento(departamentoData, cancellationToken);

                if (nuevoDepartamento == null)
                {
                    throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del departamento, verifique que los datos enviados sean validos" });
                }
            return nuevoDepartamento;
        }
    }
}

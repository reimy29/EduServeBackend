using EduServer_Plataform.Application.Services.Command.Registro;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Registro;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.registro
{
    public class CreateRegistroHandler : IRequestHandler<CreateRegistro, RegistroDTO>
    {
        private readonly IRegistro _registrorepository;
        private readonly eduserverContext _context;

        public CreateRegistroHandler(IRegistro registrorepository, eduserverContext context)
        {
            _registrorepository = registrorepository;
            _context = context;
        }
        public class ValidaRegistro : AbstractValidator<CreateRegistro>
        {
            public ValidaRegistro()
            {
            

                RuleFor(x => x.FechaRegistro).NotEmpty().WithMessage("Ingrese la fecha de registro, no se puede envia un campo vacio");              
                RuleFor(x => x.NotaFinal).NotEmpty().WithMessage("Ingrese la nota final, no se puede enviar un campo vacio");
                RuleFor(x => x.TotalPrecio).NotEmpty().WithMessage("Ingrese el total de precio, no se puede envia un campo vacio");
                RuleFor(x => x.IdGrupo).NotEmpty().WithMessage("Ingrese el grupo, no se puede enviar un campo vacio");
                RuleFor(x => x.IdEstudiante).NotEmpty().WithMessage("Ingrese el estudiante, no se puede enviar un campo vacio");
            }
        }
        public async Task<RegistroDTO> Handle(CreateRegistro request, CancellationToken cancellationToken)
        {
            // Verificar si ya existe un registro para este estudiante en este grupo
            var registroExistente = await _registrorepository.GetByEstudianteAndGrupo(request.IdEstudiante, request.IdGrupo);

            if (Enum.TryParse<RegistroEstado>(registroExistente.Estado, out var estadoEnum))
            {
                if (estadoEnum != RegistroEstado.Reprobado)
                {
                    throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El estudiante ya está registrado en este grupo y no ha reprobado." });
                }
            }
            else
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Estado del registro no válido." });
            }

            var registroData = new RegistroDTO
            {
                FechaRegistro = request.FechaRegistro,
                Estado = request.Estado,
                NotaFinal = request.NotaFinal,
                TotalPrecio = request.TotalPrecio,
                IdGrupo = request.IdGrupo,
                IdEstudiante = request.IdEstudiante

            };

            var nuevoRegistro = await _registrorepository.RegisterRegistro(registroData, cancellationToken);

            if (nuevoRegistro == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del registro, verifique que los datos enviados sean validos" });
            }
            return nuevoRegistro;
        }
    }
}

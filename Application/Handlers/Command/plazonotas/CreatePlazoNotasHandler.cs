using EduServer_Plataform.Application.Services.Command.PlazoNotas;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.PlazoNotas;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.plazonotas
{
    public class CreatePlazoNotasHandler : IRequestHandler<CreatePlazoNotas, PlazoNotasDTO>
    {
        private readonly IPlazoNotas _plazonotasrepository;
        private readonly ILogger<CreatePlazoNotasHandler> _logger;

        public CreatePlazoNotasHandler(IPlazoNotas plazonotasrepository, ILogger<CreatePlazoNotasHandler> logger)
        {
            _plazonotasrepository = plazonotasrepository;
            _logger = logger;
        }

        public class ValidaPlazoNotas : AbstractValidator<CreatePlazoNotas>
        {
            public ValidaPlazoNotas()
            {
                RuleFor(x => x.IdGrupo)
                    .NotEmpty().WithMessage("Ingrese el grupo, no se puede enviar un campo vacío");
                RuleFor(x => x.FechaInicio)
                    .NotEmpty().WithMessage("Ingrese la fecha de inicio del módulo, no se puede enviar un campo vacío");
            }
        }

        public async Task<PlazoNotasDTO> Handle(CreatePlazoNotas request, CancellationToken cancellationToken)
        {
            try
            {
                // Validación de existencia de grupo (opcional, según tu base de datos)
                if (request.IdGrupo == Guid.Empty)
                {
                    throw new HandlerException(HttpStatusCode.BadRequest, new { message = "El IdGrupo es inválido o no existe." });
                }
                // Usar la fecha fin que viene en el request (calculada en el servicio)
                var fechaFinCalculada = request.FechaFin;
                //DateTime fechaFinCalculada = request.FechaInicio.AddDays(2);

                var plazonotasData = new PlazoNotasDTO
                {
                    IdGrupo = request.IdGrupo,
                    IdDocente = request.IdDocente,
                    FechaInicio = request.FechaInicio,
                    FechaFin = fechaFinCalculada,
                    EsExtension = request.EsExtension
                };

                _logger.LogInformation("Insertando PlazoNotas: {@PlazoNotasData}", plazonotasData);

                var nuevoPlazoNotas = await _plazonotasrepository.RegisterPlazoNotas(plazonotasData, cancellationToken);

                if (nuevoPlazoNotas == null)
                {
                    _logger.LogError("No se pudo registrar el plazo de notas para el grupo {IdGrupo}", request.IdGrupo);
                    throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del plazo de notas" });
                }

                _logger.LogInformation("PlazoNotas creado exitosamente: {@NuevoPlazoNotas}", nuevoPlazoNotas);
                return nuevoPlazoNotas;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear un plazo de notas para el grupo {IdGrupo}", request.IdGrupo);
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = "Error al procesar la solicitud", server = ex.Message });
            }
        }
    }
}

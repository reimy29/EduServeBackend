using EduServer_Plataform.Application.Services.Command.Estudiante;
using EduServer_Plataform.Application.Services.Command.Persona;
using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Handlers.Command.estudiante
{
    public class RegistrarEstudiantesMasivosHandler : IRequestHandler<RegistrarEstudiantesMasivosCommand, List<EstudianteDTO>>
    {
        private readonly IMediator _mediator;

        public RegistrarEstudiantesMasivosHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<List<EstudianteDTO>> Handle(RegistrarEstudiantesMasivosCommand request, CancellationToken cancellationToken)
        {
            var resultado = new List<EstudianteDTO>();

            foreach (var excelDto in request.Estudiantes)
            {
                // 1. Crear persona
                var persona = await _mediator.Send(new CreatePersona
                {
                    Nombre = excelDto.Nombre,
                    Apellido = excelDto.Apellido,
                    Ci = excelDto.Ci,
                    Correo = excelDto.Correo,
                    Celular = excelDto.Celular,
                    Sexo = excelDto.Sexo,
                    AnioAdmision = excelDto.AnioAdmision,
                    FechaNacimiento = excelDto.FechaNacimiento,
                    IdDepartamento = excelDto.IdDepartamento,
                    IdProvincia = excelDto.IdProvincia
                }, cancellationToken);


                // 2. Crear estudiante usando la persona creada
                var estudiante = await _mediator.Send(new CreateEstudiante
                {
                    IdPersona = persona.Persona.IdPersona,
                    IdTipoAdmision = excelDto.IdTipoAdmision,
                    OrganizacionSocial = excelDto.OrganizacionSocial,
                    Credito = excelDto.Credito
                }, cancellationToken);

                resultado.Add(estudiante);
            }

            return resultado;
        }
    }
}

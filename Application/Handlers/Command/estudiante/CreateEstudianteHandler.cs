using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Estudiante;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Estudiante;
using EduServer_Plataform.Infrastructure.Helpers;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.estudiante
{
    public class CreateEstudianteHandler : IRequestHandler<CreateEstudiante, EstudianteDTO>
    {
        private readonly IEstudiante _estudianterepository;

        public CreateEstudianteHandler(IEstudiante estudianterepository)
        {
            _estudianterepository = estudianterepository;
        }

        public class ValidaEstudiante : AbstractValidator<CreateEstudiante>
        {
            public ValidaEstudiante()
            {
                RuleFor(x => x.IdPersona).NotEmpty().WithMessage("El Id Persona no puede estar con un campo vacio");               
                RuleFor(x => x.IdTipoAdmision).NotEmpty().WithMessage("El Id Tipo de Admision no puede estar vacio");
            }
        }

        public async Task<EstudianteDTO> Handle(CreateEstudiante request, CancellationToken cancellationToken)
        {
            var estudiante = new EstudianteDTO
            {
                IdPersona = request.IdPersona,
                IdOrganizacionSocial = request.IdOrganizacionSocial,
                IdTipoAdmision = request.IdTipoAdmision

            };

            var nuevoEstudiante = await _estudianterepository.RegisterEstudiante(estudiante, cancellationToken);

            if (nuevoEstudiante == null) 
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del estudiante, verifique que los datos enviados sean validos" });
            }
            return nuevoEstudiante;
        }
        
    }
}

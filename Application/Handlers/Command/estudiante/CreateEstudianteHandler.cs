using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Estudiante;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Estudiante;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.estudiante
{
    public class CreateEstudianteHandler : IRequestHandler<CreateEstudiante, string>
    {

        private readonly IMapper _mapper;
        private readonly eduserverContext _context;

        public CreateEstudianteHandler(IMapper mapper, eduserverContext context)
        {
            _mapper = mapper;
            _context = context;
        }

        public class ValidaEstudiante : AbstractValidator<CreateEstudiante>
        {
            public ValidaEstudiante()
            {
                /*RuleFor(x => x.IdPersona).NotEmpty().WithMessage("El campo persona no puede estar vacio");
                RuleFor(x => x.IdPrograma).NotEmpty().WithMessage("No se puede enviar el campo programa vacio");*/
            }
        }


        public async Task<string> Handle(CreateEstudiante request, CancellationToken cancellationToken)
        {
            var personaCi = await _context.Persona.FindAsync(request.IdPersona);

            var estudianteDto = new EstudianteDTO
            {
               /* CodEstudiante = "Est-" + personaCi.Ci,
                IdPersona = request.IdPersona,
                IdPrograma = request.IdPrograma*/
            };


            var datos = _mapper.Map<Estudiante>(estudianteDto);
            _context.Estudiante.Add(datos);

            var resultado = await _context.SaveChangesAsync(cancellationToken);

            if (resultado > 0)
            {
               /* return estudianteDto.CodEstudiante;*/
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardó los datos del estudiante, verifique que sea correcto" });
        }
    }
}

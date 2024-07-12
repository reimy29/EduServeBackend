using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Estudiante;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Estudiante;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace EduServer_Plataform.Application.Handlers.Command.estudiante
{
    public class CreateEstudianteHandler : IRequestHandler<CreateEstudiante, Guid>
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
<<<<<<< HEAD
                /*RuleFor(x => x.IdPersona).NotEmpty().WithMessage("El campo persona no puede estar vacio");
                RuleFor(x => x.IdPrograma).NotEmpty().WithMessage("No se puede enviar el campo programa vacio");*/
=======
                RuleFor(x => x.IdPersona).NotEmpty().WithMessage("El Id Persona no puede estar con un campo vacio");
                //RuleFor(x => x.IdPrograma).NotEmpty().WithMessage("No se puede enviar el campo programa vacio");
                RuleFor(x => x.IdTipoAdmision).NotEmpty().WithMessage("El Id Tipo de Admision no puede estar vacio");
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
            }
        }

        public async Task<Guid> Handle(CreateEstudiante request, CancellationToken cancellationToken)
        {
            var estudiante = new EstudianteDTO
            {
<<<<<<< HEAD
               /* CodEstudiante = "Est-" + personaCi.Ci,
                IdPersona = request.IdPersona,
                IdPrograma = request.IdPrograma*/
=======
                IdPersona = request.IdPersona,
                Org_Social = request.Org_Social,
                IdTipoAdmision = request.IdTipoAdmision
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
            };

            var resultado = await _estudianterepository.RegisterEstudiante(estudiante, cancellationToken);

            if (resultado != Guid.Empty) 
            {
<<<<<<< HEAD
               /* return estudianteDto.CodEstudiante;*/
=======
                return resultado;
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del estudiante, verifique que los datos enviados sean validos" });
        }
        
    }
}

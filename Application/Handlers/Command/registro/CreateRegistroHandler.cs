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
            var registroData = new RegistroDTO
            {
                FechaRegistro = request.FechaRegistro,
                Estado = request.Estado,
                NotaFinal = request.NotaFinal,
                TotalPrecio = request.TotalPrecio,
                IdGrupo = request.IdGrupo,
                IdEstudiante = request.IdEstudiante,
                //BLOQUE 1
                ParticipacionBloque1 = request.ParticipacionBloque1,
                WritingBloque1 = request.WritingBloque1,
                SpeakingBloque1 = request.SpeakingBloque1,
                TareasBloque1 = request.TareasBloque1,
                ExamenBloque1 = request.ExamenBloque1,
                PromedioBloque1 = request.PromedioBloque1,
                //BLOQUE 2
                ParticipacionBloque2 = request.ParticipacionBloque2,
                WritingBloque2 = request.WritingBloque2,
                SpeakingBloque2 = request.SpeakingBloque2,
                TareasBloque2 = request.TareasBloque2,
                ExamenBloque2 = request.ExamenBloque2,
                PromedioBloque2 = request.PromedioBloque2,
                //PUNTOS EXTRAS
                PuntosExtras = request.PuntosExtras
            };

            // Registrar el nuevo registro
            var nuevoRegistro = await _registrorepository.RegisterRegistro(registroData, cancellationToken);
            if (nuevoRegistro == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se guardaron los datos del registro, verifique que los datos enviados sean válidos" });
            }

            return nuevoRegistro;
        }
    }
}

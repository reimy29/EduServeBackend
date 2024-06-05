using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Actividad;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.actividad
{
    public class CreateActividadHandler : IRequestHandler<CreateActividad, object>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        public CreateActividadHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public class ValidaActividad : AbstractValidator<CreateActividad>
        {
            public ValidaActividad()
            {
                RuleFor(x => x.Nombre).NotEmpty().WithMessage("El campo nombre no puede estar vacio");
                RuleFor(x => x.Descripcion).NotEmpty().WithMessage("El campo descripcion no puede estar vacio");

            }
        }

        public async Task<object> Handle(CreateActividad request, CancellationToken cancellationToken)
        {
            Guid IdAct = Guid.NewGuid();
            var actividadDTO = new ActividadDTO
            {
                IdActividad = IdAct,
                Nombre = request.Nombre,
                Descripcion = request.Descripcion,
                Nota = request.Nota,
                Ponderacion = request.Ponderacion
            };

            var nuevaActividad = _mapper.Map<Actividad>(actividadDTO);
            _context.Actividad.Add(nuevaActividad);

            var resultado = await _context.SaveChangesAsync(cancellationToken);

            if(resultado > 0)
            {
                return new {actividadDTO.IdActividad};
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Error, no se ha logrado registrar la actividad" });

        }
    }
}

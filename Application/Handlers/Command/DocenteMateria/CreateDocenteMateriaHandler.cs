using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Docente;
using EduServer_Plataform.Application.Services.Command.DocenteMateria;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.docenteMateria
{
    public class CreateDocenteMateriaHandler : IRequestHandler<CreateDocenteMateria, int>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public CreateDocenteMateriaHandler(eduserverContext context,IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public class ValidaDocenteMateria : AbstractValidator<CreateDocenteMateria>
        {
            public ValidaDocenteMateria()
            {
                RuleFor(x => x.CodDocente).NotEmpty().WithMessage("Este campo es obligatorio. Por favor, complételo.");
                RuleFor(x => x.HoraInicio).NotEmpty().WithMessage("Este campo es obligatorio. Por favor, complételo.");
                RuleFor(x => x.HoraFin).NotEmpty().WithMessage("Este campo es obligatorio. Por favor, complételo.");
                RuleFor(x => x.HoraFin).NotEmpty().WithMessage("Por favor, complete este campo. ¡No olvide proporcionar la información necesaria!");
                RuleFor(x => x.IdGrupo).NotEmpty().WithMessage("Por favor, complete este campo. ¡No olvide proporcionar la información necesaria!");
                RuleFor(x => x.IdMateria).NotEmpty().WithMessage("Por favor, complete este campo. ¡No olvide proporcionar la información necesaria!");
            }
        }
        public async Task<int> Handle(CreateDocenteMateria request, CancellationToken cancellationToken)
        {

            Guid IdDocMat = Guid.NewGuid();

            var DocenteMateriaDTO = new DocenteMateriaDTO
            {
                IdDocenteMateria = IdDocMat,
                CodDocente = request.CodDocente,
                CuentaZoom = request.CuentaZoom,
                Contraseña = request.Contraseña,
                HoraInicio = request.HoraInicio,
                HoraFin = request.HoraFin,
                IdGrupo = request.IdGrupo,
                IdMateria = request.IdMateria,
                IdPersonalApoyo = request.IdPersonalApoyo
            };

            var datos = _mapper.Map<DocenteMateria>(DocenteMateriaDTO);

            _context.DocenteMateria.Add(datos);
            var resultado = await _context.SaveChangesAsync();

            if (resultado > 0)
            {
                return resultado;
            }
            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Oops, algo salió mal. Parece que hay un problema con los datos que enviaste. Asegúrate de proporcionar información válida y vuelve a intentarlo." });
        }
    }
}

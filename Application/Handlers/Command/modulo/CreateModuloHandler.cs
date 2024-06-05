using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Modulo;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.modulo
{
    public class CreateModuloHandler : IRequestHandler<CreateModulo, int>
    {
        
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        
        public CreateModuloHandler(eduserverContext context,IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<int> Handle(CreateModulo request, CancellationToken cancellationToken)
        {
            var contadorRegistro = 0;

            for (int mes = 1; mes <= 12; mes++)
            {
                int sem = (mes <= 6) ? 1 : 2;
                Guid IdMod = Guid.NewGuid();
                var ModuloDTO = new ModuloDTO
                {
                    IdModulo = IdMod,
                    Anio = DateTime.Now.Year.ToString(),
                    Mes = mes.ToString(),
                    Semestre = sem.ToString(),
                };

                var datos = _mapper.Map<Modulo>(ModuloDTO);

                _context.Modulo.Add(datos);

                var resultado = await _context.SaveChangesAsync();

                if (resultado > 0)
                {
                    contadorRegistro += resultado ;
                }
                else
                {
                    throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Oops, algo salió mal. vuelve a intentarlo." });
                }
            }

            if (contadorRegistro == 12)
            {
                return contadorRegistro;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Oops, algo salió mal. vuelve a intentarlo." });
        }
    }
}

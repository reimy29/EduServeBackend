using AutoMapper;
using EduServer_Plataform.Application.Services.Command.EstudianteMateria;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.registro
{
    public class CreateRegistroHandler : IRequestHandler<CreateRegistro, int>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;

        public CreateRegistroHandler(eduserverContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<int> Handle(CreateRegistro request, CancellationToken cancellationToken)
        {
            Guid IdReg = Guid.NewGuid();

            var tipo = new RegistroDTO
            {
                IdRegistro = IdReg,
                FechaRegistro = DateTime.Now,
                Estado =  request.Estado,
                TotalPrecio = request.TotalPrecio,
                IdGrupo = request.IdGrupo,
                IdEstudiante = request.IdEstudiante,
                NotaFinal= request.NotaFinal

            };

            var estudianteMateria = _mapper.Map<Registro>(tipo);
            _context.Registro.Add(estudianteMateria);

            var resultado = await _context.SaveChangesAsync(cancellationToken);


            if (resultado > 0)
            {
                return resultado;
            }

            throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Error, no se ha logrado registrar al estudiante" });
        }
    }
}

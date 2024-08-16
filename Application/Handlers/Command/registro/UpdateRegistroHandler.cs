using EduServer_Plataform.Application.Services.Command.Registro;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using EduServer_Plataform.Infrastructure.Persistence;
using AutoMapper;
using MediatR;
using System.Net;
using EduServer_Plataform.Domain.Models;

namespace EduServer_Plataform.Application.Handlers.Command.registro
{
    public class UpdateRegistroHandler : IRequestHandler<UpdateRegistro, RegistroDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public UpdateRegistroHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public async Task<RegistroDTO> Handle(UpdateRegistro request, CancellationToken cancellationToken)
        {
            var registro = await _context.Registro.FindAsync(request.IdRegistro);
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            registro.FechaRegistro = request.FechaRegistro ?? registro.FechaRegistro;
            if (request.Estado != null)
            {
                if (Enum.TryParse<RegistroEstado>(request.Estado, out var estado))
                {
                    registro.Estado = estado;
                }
                else
                {
                    // Puedes manejar el error aquí, lanzando una excepción, registrando el error, etc.
                    throw new ArgumentException($"Estado inválido: {request.Estado}");
                }
            }
            //registro.Estado = request.Estado ?? registro.Estado;
            registro.NotaFinal = request.NotaFinal ?? registro.NotaFinal;
            registro.TotalPrecio = request.TotalPrecio ?? registro.TotalPrecio;
            registro.IdGrupo = request.IdGrupo ?? registro.IdGrupo;
            registro.IdEstudiante = request.IdEstudiante ?? registro.IdEstudiante;
            registro.ActualizadoEn = DateTime.Now;
            registro.ActualizadoPor = userNameSesion;

            await _context.SaveChangesAsync(cancellationToken);
            var registroActualizado = _mapper.Map<RegistroDTO>(registro);
            return registroActualizado;
        }
    }
}

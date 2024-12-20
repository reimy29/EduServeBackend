using EduServer_Plataform.Application.Services.Command.Registro;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using EduServer_Plataform.Infrastructure.Configuration.Dapper.Registro;
using EduServer_Plataform.Infrastructure.Persistence;
//using AutoMapper;
using MediatR;
//using System.Net;
using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Infrastructure.Helpers;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.registro
{
    public class UpdateRegistroHandler : IRequestHandler<UpdateRegistro, RegistroDTO>
    {
        private readonly eduserverContext _context;
        private readonly IRegistro _registrorepository;
        //private readonly IMapper _mapper;
        //private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public UpdateRegistroHandler(eduserverContext context, IRegistro registrorepository, IUserSesion userSesion)
        {
            _context = context;
            _registrorepository = registrorepository;
            //_mapper = mapper;
            //_httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }
        public async Task<RegistroDTO> Handle(UpdateRegistro request, CancellationToken cancellationToken)
        {
            // Obtener el registro actual de la base de datos
            var registroExistente = await _registrorepository.ObtenerRegistroId(request.IdRegistro);

            if (registroExistente == null)
            {
                throw new HandlerException(HttpStatusCode.NotFound, new { message = "El registro no existe." });
            }

            // Construir el objeto RegistroDTO usando valores actuales si no se envían
            var registroData = new RegistroDTO
            {
                IdRegistro = request.IdRegistro,
                FechaRegistro = request.FechaRegistro ?? registroExistente.FechaRegistro,
                Estado = request.Estado ?? registroExistente.Estado,
                NotaFinal = request.NotaFinal ?? registroExistente.NotaFinal,
                TotalPrecio = request.TotalPrecio ?? registroExistente.TotalPrecio,
                IdGrupo = request.IdGrupo ?? registroExistente.IdGrupo, // Mantener el valor actual si no se envía
                IdEstudiante = request.IdEstudiante ?? registroExistente.IdEstudiante, // Mantener el valor actual si no se envía
                //Bloque 1
                ParticipacionBloque1 = request.ParticipacionBloque1 ?? registroExistente.ParticipacionBloque1,
                WritingBloque1 = request.WritingBloque1 ?? registroExistente.WritingBloque1,
                SpeakingBloque1 = request.SpeakingBloque1 ?? registroExistente.SpeakingBloque1,
                TareasBloque1 = request.TareasBloque1 ?? registroExistente.TareasBloque1,
                ExamenBloque1 = request.ExamenBloque1 ?? registroExistente.ExamenBloque1,
                PromedioBloque1 = request.PromedioBloque1 ?? registroExistente.PromedioBloque1,
                //Bloque 2
                ParticipacionBloque2 = request.ParticipacionBloque2 ?? registroExistente.ParticipacionBloque2,
                WritingBloque2 = request.WritingBloque2 ?? registroExistente.WritingBloque2,
                SpeakingBloque2 = request.SpeakingBloque2 ?? registroExistente.SpeakingBloque2,
                TareasBloque2 = request.TareasBloque2 ?? registroExistente.TareasBloque2,
                ExamenBloque2 = request.ExamenBloque2 ?? registroExistente.ExamenBloque2,
                PromedioBloque2 = request.PromedioBloque2 ?? registroExistente.PromedioBloque2,
                //Punto Extra
                PuntosExtras = request.PuntosExtras ?? registroExistente.PuntosExtras,
                ActualizadoEn = DateTime.Now,
                ActualizadoPor = "UsuarioActual" // Puedes obtenerlo del contexto de sesión
            };

            // Llamar al repositorio para actualizar el registro
            var registroActualizado = await _registrorepository.UpdateRegistro(registroData, cancellationToken);

            if (registroActualizado == null)
            {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se pudo actualizar el registro." });
            }

            return registroActualizado;
        }

        /*public async Task<RegistroDTO> Handle(UpdateRegistro request, CancellationToken cancellationToken)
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
        }*/
    }
}

using AutoMapper;
using EduServer_Plataform.Application.Services.Command.Estudiante;
using EduServer_Plataform.Controllers.ModelsDTO;
using EduServer_Plataform.Infrastructure.Security.TokenJwt.Contrato;
using EduServer_Plataform.Infrastructure.Helpers;
using EduServer_Plataform.Infrastructure.Persistence;
using EduServer_Plataform.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using MediatR;
using System.Net;

namespace EduServer_Plataform.Application.Handlers.Command.estudiante
{
    public class UpdateEstudianteHandler : IRequestHandler<UpdateEstudiante, EstudianteDTO>
    {
        private readonly eduserverContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSesion _userSesion;

        public UpdateEstudianteHandler(eduserverContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUserSesion userSesion)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userSesion = userSesion;
        }

        public class ValidaEstudiante : AbstractValidator<UpdateEstudiante>
        {
            public ValidaEstudiante()
            {                                
                RuleFor(x => x. IdTipoAdmision).NotEmpty(). WithMessage("El id de tipo de admision no puede estar vacio el campo");
            }
        }
        public async Task<EstudianteDTO> Handle(UpdateEstudiante request, CancellationToken cancellationToken)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                // 1. Obtener el estudiante y su tipo de admisión
                var estudiante = (Estudiante)_httpContextAccessor.HttpContext.Items["Estudiante"];
                var tipoAdmision = await _context.TipoAdmision
                    .FirstOrDefaultAsync(t => t.IdTipoAdmision == (request.IdTipoAdmision ?? estudiante.IdTipoAdmision), cancellationToken);

                if (tipoAdmision == null)
                {
                    throw new HandlerException(HttpStatusCode.BadRequest, new { message = "Tipo de admisión no válido." });
                }

                // 2. Determinar si el estudiante es Regular o Becario
                bool esRegular = tipoAdmision.Nombre.Equals("Regular", StringComparison.OrdinalIgnoreCase);
                bool esBecario = tipoAdmision.Nombre.Equals("Becario", StringComparison.OrdinalIgnoreCase);

                // 3. Forzar crédito a 0 si es Regular
                if (esRegular)
                {
                    request.Credito = 0; // Ignorar cualquier valor recibido
                }

                // 4. Validar crédito para Becarios
                if (esBecario)
                {
                    if (request.Credito == null || request.Credito < 0)
                    {
                        throw new HandlerException(HttpStatusCode.BadRequest, new
                        {
                            message = "El crédito de un becario no puede ser negativo."
                        });
                    }
                }

                // 5. Actualizar campos
                estudiante.OrganizacionSocial = request.OrganizacionSocial ?? estudiante.OrganizacionSocial;
                estudiante.Credito = request.Credito ?? estudiante.Credito;
                estudiante.IdTipoAdmision = request.IdTipoAdmision ?? estudiante.IdTipoAdmision;
                estudiante.ActualizadoEn = DateTime.Now;
                estudiante.ActualizadoPor = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

                // 6. Guardar cambios
                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                var estudianteActualizado = _mapper.Map<EstudianteDTO>(estudiante);
                return estudianteActualizado;
            }
            catch (HandlerException)
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                throw new HandlerException(HttpStatusCode.InternalServerError, new { message = ex.Message });
            }
        }
        /*public async Task<EstudianteDTO> Handle(UpdateEstudiante request, CancellationToken cancellationToken)
        {
            
            var estudiante = (Estudiante)_httpContextAccessor.HttpContext.Items["Estudiante"];
            var userNameSesion = _userSesion.ObtenerUsuarioSesion() ?? "Usuario desconocido";

            estudiante.OrganizacionSocial = request.OrganizacionSocial ?? estudiante.OrganizacionSocial;
            estudiante.Credito = request.Credito ?? estudiante.Credito;
            estudiante.IdTipoAdmision = request.IdTipoAdmision ?? estudiante.IdTipoAdmision;
            estudiante.ActualizadoEn = DateTime.Now;
            estudiante.ActualizadoPor = userNameSesion;
            await _context.SaveChangesAsync(cancellationToken);
            var estudianteActualizado = _mapper.Map<EstudianteDTO>(estudiante);
            if (estudianteActualizado == null)
                {
                throw new HandlerException(HttpStatusCode.BadRequest, new { message = "No se actualizaron los datos del estudiante, verifique que los datos enviados sean validos" });
                }
            return estudianteActualizado;
           
        }*/
    }
}
